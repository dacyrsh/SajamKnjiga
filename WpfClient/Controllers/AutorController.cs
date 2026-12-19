using System;
using System.Collections.Generic;
using System.Text;
using Core.DAO;
using Core.Models;

namespace WpfClient.Controllers
{
    public class AutorController
    {
        private readonly AutorDAO _autorDAO = new();
        private readonly AdresaDAO _adresaDAO = new ();
        public List<Autor> GetAll()
        {
            return _autorDAO.GetAll();
        }

        public bool PostojiLicna(string broj)
        {
            return _autorDAO.GetAll().Any(a => a.Licna_karta == broj);
        }

        public void Dodaj(Autor autor, Adresa adresa)
        {
            _adresaDAO.Add(adresa);
            autor.IDAdrese = adresa.Id;

            _autorDAO.Add(autor);
        }
    }
}
