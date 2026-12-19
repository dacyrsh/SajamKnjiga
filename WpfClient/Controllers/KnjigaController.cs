using Core.DAO;
using System;
using System.Collections.Generic;
using System.Text;
using Core.DAO;
using Core.Models;

namespace WpfClient.Controllers
{
    public class KnjigaController
    {
        private readonly KnjigaDAO _knjigaDAO = new();

        public List<Knjiga> GetAll()
        {
            return _knjigaDAO.GetAll();
        }

        public static string NormalizujISBN(string isbn)
        {
            return isbn.Replace("-", "").Replace(" ", "").ToUpperInvariant();
        }

        public bool PostojiISBN(string isbn)
        {
            return _knjigaDAO.GetAll().Any(k => NormalizujISBN(k.ISBN1) == NormalizujISBN(isbn));
        }

        public void Dodaj(Knjiga knjiga)
        {
            _knjigaDAO.Add(knjiga);
        }

        public List<Knjiga> GetKnjigeAutora(Autor autor)
        {
            return _knjigaDAO.GetAll().Where(k => autor.IDNapisanih_knjiga.Contains(k.Id)).ToList();
        }

        public void UkloniAutora(int autorId)
        {
            foreach(Knjiga knjiga in _knjigaDAO.GetAll())
            {
                if(knjiga.IDAutora.Contains(autorId))
                {
                    knjiga.IDAutora.RemoveAll(id => id == autorId);

                    _knjigaDAO.Update(knjiga);
                }
            }
        }
    }
}
