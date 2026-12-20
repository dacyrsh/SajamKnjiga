using System;
using System.Collections.Generic;
using System.Text;
using Core.DAO;
using Core.Models;

namespace WpfClient.Controllers
{
    internal class PosetilacController
    {
        private readonly PosetilacDAO _posetilacDAO = new();
        private readonly AdresaDAO _adresaDAO = new();

        public List<Posetilac> GetAll()
        {
            return _posetilacDAO.GetAll();
        }

        public Posetilac GetById(int id)
        {
            return _posetilacDAO.GetById(id);
        }

        public Adresa GetAdresa(int id)
        {
            return _adresaDAO.GetById(id);
        }
        public void Dodaj(Posetilac posetilac)
        {
            _posetilacDAO.Add(posetilac);
        }
    }
}
