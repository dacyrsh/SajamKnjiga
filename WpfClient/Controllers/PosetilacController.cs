using System;
using System.Collections.Generic;
using System.Text;
using Core.DAO;
using Core.Models;

namespace WpfClient.Controllers
{
    public class PosetilacController
    {
        private readonly PosetilacDAO _posetilacDAO = new();
        private readonly AdresaDAO _adresaDAO = new();

        public List<Adresa> GetSveAdrese()
        {
            return _adresaDAO.GetAll();
        }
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
        public bool Izmeni(Posetilac posetilac)
        {
            Posetilac postojeci = _posetilacDAO.GetById(posetilac.Id);
            if (postojeci == null)
                return false;

            _posetilacDAO.Update(posetilac);
            return true;
        }
    }
}
