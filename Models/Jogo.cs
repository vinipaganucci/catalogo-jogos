using System.Collections.Generic;
using System.Linq;

namespace catalogo_jogos.Models
{
    public class Jogo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Year { get; set; }
        public bool FinishedInThisYear { get; set; }
        public string Grade { get; set; }
        public bool EverCompleted { get; set; }
        public bool IsLastFinished { get; set; }
        public int Ordem { get; set; }
        public string CoverUrl { get; set; }
        public string DlcUrl1 { get; set; }
        public string DlcUrl2 { get; set; }
        public string DlcUrl3 { get; set; }
        public string DlcUrl4 { get; set; }
        public string YoutubeUrl { get; set; }
        public bool Platinado { get; set; }
        public string Analise { get; set; }

        public List<string> Dlcs { get; set; } = new List<string>();

        public List<string> TodasDlcs
        {
            get
            {
                var lista = new List<string>();
                if (!string.IsNullOrWhiteSpace(DlcUrl1)) lista.Add(DlcUrl1.Trim());
                if (!string.IsNullOrWhiteSpace(DlcUrl2)) lista.Add(DlcUrl2.Trim());
                if (!string.IsNullOrWhiteSpace(DlcUrl3)) lista.Add(DlcUrl3.Trim());
                if (!string.IsNullOrWhiteSpace(DlcUrl4)) lista.Add(DlcUrl4.Trim());
                if (Dlcs != null)
                {
                    lista.AddRange(Dlcs.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()));
                }
                return lista;
            }
        }
    }
}