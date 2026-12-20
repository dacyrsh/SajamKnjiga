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

        public bool PostojiLicna(string broj, int? izuzmiId = null)
        {
            return _autorDAO.GetAll().Any(a => a.Licna_karta == broj.Trim() && a.Id != izuzmiId);
        }

        public void Dodaj(Autor autor, Adresa adresa)
        {
            autor.IDAdrese = PronadjiIliDodajAdresu(adresa);
            _autorDAO.Add(autor);
        }

        public Adresa? GetAdresa(int id)
        {
            return _adresaDAO.GetById(id);
        }

        public bool Izmeni(Autor autor, Adresa adresa)
        {
            Autor postojeci = _autorDAO.GetById(autor.Id);

            if (postojeci == null) 
                    return false;

            Adresa? staraAdresa = GetAdresa(postojeci.IDAdrese);
            if(adresa == null)
            {
                postojeci.IDAdrese = -1;
            }
            else if (staraAdresa == null || staraAdresa.Ulica != adresa.Ulica || staraAdresa.Broj != adresa.Broj || staraAdresa.Grad != adresa.Grad || staraAdresa.Drzava != adresa.Drzava)
            {
                postojeci.IDAdrese = PronadjiIliDodajAdresu(adresa);
            }

            postojeci.Ime = autor.Ime;
            postojeci.Prezime = autor.Prezime;
            postojeci.Datum = autor.Datum;
            postojeci.Telefon = autor.Telefon;
            postojeci.Email = autor.Email;
            postojeci.Licna_karta = autor.Licna_karta;
            postojeci.Godine_iskustva = autor.Godine_iskustva;


            _autorDAO.Update(postojeci);
            return true;
        }

        private int PronadjiIliDodajAdresu(Adresa adresa)
        {
            Adresa? postojeca = _adresaDAO.GetAll().FirstOrDefault(a =>
                string.Equals(a.Ulica.Trim(), adresa.Ulica.Trim(), StringComparison.OrdinalIgnoreCase) &&
                string.Equals(a.Broj.Trim(), adresa.Broj.Trim(), StringComparison.OrdinalIgnoreCase) &&
                string.Equals(a.Grad.Trim(), adresa.Grad.Trim(), StringComparison.OrdinalIgnoreCase) &&
                string.Equals(a.Drzava.Trim(), adresa.Drzava.Trim(), StringComparison.OrdinalIgnoreCase));

            if(postojeca != null)
            {
                return postojeca.Id;
            }

            _adresaDAO.Add(adresa);

            return adresa.Id;
        }

        public bool Obrisi(int autorId, KnjigaController knjigaController)
        {
            Autor autor = _autorDAO.GetById(autorId);

            if (autor == null)
                return false;

            knjigaController.UkloniAutora(autorId);

            IzdavacDAO _izdavacDAO = new IzdavacDAO();

            foreach(Izdavac izdavac in _izdavacDAO.GetAll().ToList())
            {
                bool promenjen = false;

                if(izdavac.Autori.Contains(autorId))
                {
                    izdavac.Autori.RemoveAll(id => id == autorId);
                    promenjen = true;
                }

                if(izdavac.IDsefa == autorId)
                {
                    izdavac.IDsefa = -1;
                    promenjen = true;
                }

                if(promenjen)
                {
                    _izdavacDAO.Update(izdavac);
                }
            }

            _autorDAO.Remove(autorId);

            return true;
        }

        public void UkloniKnjigu(int knjigaId)
        {
            foreach(Autor autor in _autorDAO.GetAll().ToList())
            {
                if (autor.IDNapisanih_knjiga.Contains(knjigaId))
                {
                    autor.IDNapisanih_knjiga.RemoveAll(id => id == knjigaId);
                    _autorDAO.Update(autor);
                }

            }
        }
    }
}
