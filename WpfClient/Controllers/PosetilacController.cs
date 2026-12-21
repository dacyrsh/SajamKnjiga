using System;
using System.Collections.Generic;
using System.Text;
using Core.DAO;
using Core.Models;
using System.Linq;

namespace WpfClient.Controllers
{
    public class PosetilacController
    {
        private readonly PosetilacDAO _posetilacDAO = new();
        private readonly AdresaDAO _adresaDAO = new();

        public event Action? PosetiociPromenjeni;
        private void ObavestiOPromeni()
        {
            PosetiociPromenjeni?.Invoke();
        }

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
            ObavestiOPromeni();
        }
        public bool Izmeni(Posetilac posetilac)
        {
            Posetilac postojeci = _posetilacDAO.GetById(posetilac.Id);
            if (postojeci == null)
                return false;

            _posetilacDAO.Update(posetilac);
            ObavestiOPromeni();
            return true;
        }
        public bool Obrisi(int idPosetioca)
        {
            Posetilac posetilac = _posetilacDAO.GetById(idPosetioca);
            if (posetilac == null)
                return false;

            KupovinaDAO kupovinaDAO = new KupovinaDAO();
            KnjigaDAO knjigaDAO = new KnjigaDAO();

            // 1. Brisanje svih kupovina posetioca
            var kupovine = kupovinaDAO.GetAll()
                .Where(k => k.IDposetioca == idPosetioca)
                .ToList();
            foreach (var kupovina in kupovine)
            {
                kupovinaDAO.Remove(kupovina.Id);
            }

            // 2. Uklanjanje posetioca iz knjiga
            foreach (var knjiga in knjigaDAO.GetAll().ToList())
            {
                int uklonjeniKupci =
                    knjiga.IDKupaca.RemoveAll(id => id == idPosetioca);
                int uklonjeneZelje =
                    knjiga.IDZelja.RemoveAll(id => id == idPosetioca);

                if (uklonjeniKupci > 0 || uklonjeneZelje > 0)
                {
                    knjigaDAO.Update(knjiga);
                }
            }
            // 3. Brisanje posetioca
            _posetilacDAO.Remove(idPosetioca);
            return true;
        }
        public void Save()
        {
            _posetilacDAO.Save();
            _adresaDAO.Save();
        }
    }
}
