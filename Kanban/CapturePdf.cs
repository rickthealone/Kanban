using System;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Printing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Xml.Linq;
using Path = System.IO.Path;
using System.Windows.Xps.Packaging;

namespace Kanban
{
    public static class CapturePdf
    {
        private const string ImprimantePdf = "Microsoft Print to PDF";

        // A0 paysage en unités WPF (1/96 pouce) : 1189 x 841 mm
        private const double A0Largeur = 4493.76;
        private const double A0Hauteur = 3178.56;
        private const double Marge = 20;

        /// <summary>
        /// Enregistre l'élément indiqué en PDF vectoriel A0 (paysage) dans le répertoire EmplCapture.
        /// Un chemin relatif est interprété par rapport à l'emplacement de l'exécutable.
        /// Retourne le chemin du fichier créé.
        /// </summary>
        public static string Generer(FrameworkElement element, string? repertoire)
        {
            if (string.IsNullOrWhiteSpace(repertoire))
                throw new InvalidOperationException("Le répertoire de capture (EmplCapture) n'est pas défini dans les préférences.");

            if (!Path.IsPathRooted(repertoire))
                repertoire = Path.Combine(AppContext.BaseDirectory, repertoire);
            repertoire = Path.GetFullPath(repertoire);
            Directory.CreateDirectory(repertoire);
            string chemin = Path.Combine(repertoire, $"Kanban_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");

            byte[] xps = CreerXps(element);
            Imprimer(xps, Serialiser(CreerTicket()), chemin);
            return chemin;
        }

        // Le visuel est écrit directement (sans VisualBrush) pour rester vectoriel dans le XPS puis le PDF
        private static byte[] CreerXps(FrameworkElement element)
        {
            using var ms = new MemoryStream();
            using (var package = Package.Open(ms, FileMode.Create, FileAccess.ReadWrite))
            {
                using (var xps = new XpsDocument(package))
                {
                    XpsDocument.CreateXpsDocumentWriter(xps).Write(element);
                }
                AjusterPageA0(package);
            }
            return ms.ToArray();
        }

        // Write(Visual) produit une page de la taille du visuel : on la passe en A0 et on met le contenu à l'échelle
        private static void AjusterPageA0(Package package)
        {
            var part = package.GetParts().First(p => p.Uri.ToString().EndsWith(".fpage", StringComparison.OrdinalIgnoreCase));
            XDocument doc;
            using (var lecture = part.GetStream(FileMode.Open, FileAccess.Read))
                doc = XDocument.Load(lecture);

            var racine = doc.Root!;
            XNamespace ns = racine.Name.Namespace;
            double largeur = double.Parse((string)racine.Attribute("Width")!, CultureInfo.InvariantCulture);
            double hauteur = double.Parse((string)racine.Attribute("Height")!, CultureInfo.InvariantCulture);

            double zoneL = A0Largeur - 2 * Marge;
            double zoneH = A0Hauteur - 2 * Marge;
            double ratio = Math.Min(zoneL / largeur, zoneH / hauteur);
            double dx = Marge + (zoneL - largeur * ratio) / 2;

            var canvas = new XElement(ns + "Canvas",
                new XAttribute("RenderTransform", string.Format(CultureInfo.InvariantCulture,
                    "{0},0,0,{0},{1},{2}", ratio, dx, Marge)));
            foreach (var enfant in racine.Elements().Where(e => e.Name.LocalName != "FixedPage.Resources").ToList())
            {
                enfant.Remove();
                canvas.Add(enfant);
            }
            racine.Add(canvas);
            racine.SetAttributeValue("Width", A0Largeur.ToString(CultureInfo.InvariantCulture));
            racine.SetAttributeValue("Height", A0Hauteur.ToString(CultureInfo.InvariantCulture));

            using var ecriture = part.GetStream(FileMode.Create, FileAccess.Write);
            doc.Save(ecriture);
        }

        private static PrintTicket CreerTicket()
        {
            using var serveur = new LocalPrintServer();
            using var file = serveur.GetPrintQueue(ImprimantePdf);
            var ticket = file.DefaultPrintTicket;
            ticket.PageMediaSize = new PageMediaSize(PageMediaSizeName.ISOA0, A0Hauteur, A0Largeur);
            ticket.PageOrientation = PageOrientation.Landscape;
            return ticket;
        }

        private static byte[] Serialiser(PrintTicket ticket)
        {
            using var ms = new MemoryStream();
            ticket.SaveTo(ms);
            return ms.ToArray();
        }

        private static void Imprimer(byte[] xps, byte[] ticket, string chemin)
        {
            using var termine = new ManualResetEvent(false);
            int hr = StartXpsPrintJob(ImprimantePdf, "Kanban", chemin, IntPtr.Zero,
                termine.SafeWaitHandle.DangerousGetHandle(), null, 0,
                out IXpsPrintJob job, out IXpsPrintJobStream flux, out IXpsPrintJobStream fluxTicket);
            if (hr != 0)
                Marshal.ThrowExceptionForHR(hr);

            Ecrire(fluxTicket, ticket);
            Ecrire(flux, xps);

            if (!termine.WaitOne(TimeSpan.FromMinutes(5)))
            {
                job.Cancel();
                throw new TimeoutException("La génération du PDF a dépassé le délai imparti.");
            }

            job.GetJobStatus(out XPS_JOB_STATUS statut);
            if (statut.completion != XPS_JOB_COMPLETION.Completed)
                throw new InvalidOperationException($"L'impression PDF a échoué ({statut.completion}, 0x{statut.jobStatus:X8}).");
        }

        private static void Ecrire(IXpsPrintJobStream flux, byte[] donnees)
        {
            const int Bloc = 1 << 16;
            for (int offset = 0; offset < donnees.Length; offset += Bloc)
            {
                int n = Math.Min(Bloc, donnees.Length - offset);
                var morceau = new byte[n];
                Array.Copy(donnees, offset, morceau, 0, n);
                flux.Write(morceau, (uint)n, out _);
            }
            flux.Close();
        }

        private enum XPS_JOB_COMPLETION { InProgress = 0, Completed = 1, Cancelled = 2, Failed = 3 }

        [StructLayout(LayoutKind.Sequential)]
        private struct XPS_JOB_STATUS
        {
            public uint jobId;
            public int currentDocument;
            public int currentPage;
            public int currentPageTotal;
            public XPS_JOB_COMPLETION completion;
            public int jobStatus;
        }

        [ComImport, Guid("5ab89b06-8194-425f-ab3b-d7a96e350161"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IXpsPrintJob
        {
            void Cancel();
            void GetJobStatus(out XPS_JOB_STATUS jobStatus);
        }

        [ComImport, Guid("7a77dc5f-45d6-4dff-9307-d8cb846347ca"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IXpsPrintJobStream
        {
            void Read(IntPtr pv, uint cb, out uint pcbRead);
            void Write([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pv, uint cb, out uint pcbWritten);
            void Close();
        }

        [DllImport("XpsPrint.dll", CharSet = CharSet.Unicode)]
        private static extern int StartXpsPrintJob(
            string printerName, string jobName, string outputFileName,
            IntPtr progressEvent, IntPtr completionEvent,
            byte[]? printablePagesOn, uint printablePagesOnCount,
            [MarshalAs(UnmanagedType.Interface)] out IXpsPrintJob xpsPrintJob,
            [MarshalAs(UnmanagedType.Interface)] out IXpsPrintJobStream documentStream,
            [MarshalAs(UnmanagedType.Interface)] out IXpsPrintJobStream printTicketStream);
    }
}
