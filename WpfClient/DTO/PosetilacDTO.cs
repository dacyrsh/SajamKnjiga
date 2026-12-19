using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace WpfClient.DTO
{
    internal class PosetilacDTO
    {
        public int Id { get; set; }
        public string ClanskaKarta { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Adresa { get; set; }
        public string Status { get; set; }

        public PosetilacDTO(Posetilac posetilac, Adresa adresa)
        {
            Id = posetilac.Id;
            ClanskaKarta = posetilac.Clanska_karta;
            Ime = posetilac.Ime;
            Prezime = posetilac.Prezime;

            if (adresa != null)
            {
                Adresa = adresa.ToString();
            }
            else
            {
                Adresa = "Nepoznata adresa";
            }

            Status = posetilac.Status.ToString();
        }
    }
}

