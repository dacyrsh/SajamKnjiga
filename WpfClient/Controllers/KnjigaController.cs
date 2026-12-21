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

        public event Action? KnjigePromenjene;
        private void ObavestiOPromeni()
        {
            KnjigePromenjene?.Invoke();
        }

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
            ObavestiOPromeni();
        }

        public bool Izmeni(Knjiga izmenjenaKnjiga)
        {
            Knjiga postojecaKnjiga = _knjigaDAO.GetById(izmenjenaKnjiga.Id);

            if (postojecaKnjiga == null)
                return false;

            bool isbnZauzet = _knjigaDAO.GetAll().Any(k =>
                k.Id != izmenjenaKnjiga.Id &&
                NormalizujISBN(k.ISBN1) == NormalizujISBN(izmenjenaKnjiga.ISBN1));

            if (isbnZauzet)
                return false;

            postojecaKnjiga.ISBN1 = izmenjenaKnjiga.ISBN1;
            postojecaKnjiga.Naziv = izmenjenaKnjiga.Naziv;
            postojecaKnjiga.Zanr = izmenjenaKnjiga.Zanr;
            postojecaKnjiga.Godina_izdanja = izmenjenaKnjiga.Godina_izdanja;
            postojecaKnjiga.Cena = izmenjenaKnjiga.Cena;
            postojecaKnjiga.Br_strana = izmenjenaKnjiga.Br_strana;
            
            int stariIzdavacId = postojecaKnjiga.IDIzdavaca;
            postojecaKnjiga.IDIzdavaca = izmenjenaKnjiga.IDIzdavaca;
            _knjigaDAO.Update(postojecaKnjiga);

            if (stariIzdavacId != postojecaKnjiga.IDIzdavaca)
            {
                AzurirajIzdavace(postojecaKnjiga, stariIzdavacId);
            }
            ObavestiOPromeni();

            return true;
        }

        private void AzurirajIzdavace(Knjiga knjiga, int stariIzdavacId)
        {
            IzdavacDAO izdavacDAO = new IzdavacDAO();

            foreach (Izdavac izdavac in izdavacDAO.GetAll().ToList())
            {
                if (izdavac.Id == stariIzdavacId)
                {
                    izdavac.Knjige.RemoveAll(id => id == knjiga.Id);
                }

                if (izdavac.Id == knjiga.IDIzdavaca)
                {
                    if (!izdavac.Knjige.Contains(knjiga.Id))
                    {
                        izdavac.Knjige.Add(knjiga.Id);
                    }
                }

                if (izdavac.Id == stariIzdavacId ||
                    izdavac.Id == knjiga.IDIzdavaca)
                {
                    izdavac.Autori = _knjigaDAO.GetAll()
                        .Where(k => izdavac.Knjige.Contains(k.Id))
                        .SelectMany(k => k.IDAutora)
                        .Distinct()
                        .ToList();

                    if (izdavac.IDsefa != -1 &&
                        !izdavac.Autori.Contains(izdavac.IDsefa))
                    {
                        izdavac.IDsefa = -1;
                    }

                    izdavacDAO.Update(izdavac);
                }
            }
        }

        public List<Knjiga> GetKnjigeAutora(Autor autor)
        {
            return _knjigaDAO.GetAll().Where(k => autor.IDNapisanih_knjiga.Contains(k.Id)).ToList();
        }

        public void UkloniAutora(int autorId)
        {
            foreach(Knjiga knjiga in _knjigaDAO.GetAll().ToList())
            {
                if(knjiga.IDAutora.Contains(autorId))
                {
                    knjiga.IDAutora.RemoveAll(id => id == autorId);

                    _knjigaDAO.Update(knjiga);
                }
            }
        }

        public bool Obrisi(int knjigaId, AutorController autorController)
        {
            Knjiga knjiga = _knjigaDAO.GetById(knjigaId);

            if (knjiga == null)
                return false;

            autorController.UkloniKnjigu(knjigaId);

            UkloniKnjiguKodIzdavaca(knjiga);
            UkloniKupovineIZelje(knjigaId);

            _knjigaDAO.Remove(knjigaId);
            ObavestiOPromeni();

            return true;
        }

        private void UkloniKnjiguKodIzdavaca(Knjiga knjiga)
        {
            IzdavacDAO _izdavacDAO = new IzdavacDAO();

            foreach(Izdavac izdavac in _izdavacDAO.GetAll().ToList())
            {
                if(izdavac.Knjige.Contains(knjiga.Id) || izdavac.Id == knjiga.IDIzdavaca)
                {
                    izdavac.Knjige.RemoveAll(id => id == knjiga.Id);

                    izdavac.Autori = _knjigaDAO.GetAll().Where(k => izdavac.Knjige.Contains(k.Id)).SelectMany(k => k.IDAutora).Distinct().ToList();

                    if(izdavac.IDsefa != -1 && !izdavac.Autori.Contains(izdavac.IDsefa))
                    {
                        izdavac.IDsefa = -1;
                    }

                    _izdavacDAO.Update(izdavac);
                }
            }
        }

        private void UkloniKupovineIZelje(int knjigaId)
        {
            KupovinaDAO kupovinaDAO = new KupovinaDAO();
            PosetilacDAO posetilacDAO = new PosetilacDAO();

            List<Kupovina> kupovineZaBrisanje = kupovinaDAO.GetAll().Where(k => k.IDknjige == knjigaId).ToList();

            List<int> idKupovina = kupovineZaBrisanje.Select(k => k.Id).ToList();

            foreach(Kupovina kupovina in kupovineZaBrisanje)
            {
                kupovinaDAO.Remove(kupovina.Id);
            }

            foreach(Posetilac posetilac in posetilacDAO.GetAll().ToList())
            {
                bool promenjenaListaZelja = posetilac.Lista_zelja.RemoveAll(id => id == knjigaId) > 0;

                bool promenjeneKupovine = posetilac.Kupljene_knjige.RemoveAll(id => idKupovina.Contains(id)) > 0;

                bool kupac = kupovineZaBrisanje.Any(k => k.IDposetioca == posetilac.Id);

                if(promenjeneKupovine || kupac)
                {
                    List<Kupovina> preostaleKupovine = kupovinaDAO.GetAll().Where(k => k.IDposetioca == posetilac.Id).ToList();
                    posetilac.Ocena_recenzija = preostaleKupovine.Count == 0 ? 0 : preostaleKupovine.Average(k => k.Ocena);

                }

                if (promenjenaListaZelja || promenjeneKupovine || kupac)
                {
                    posetilacDAO.Update(posetilac);
                }
            }
        }
    }
}
