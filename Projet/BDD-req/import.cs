using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Projet.BDD_req
{
    
    public class Participant // Correspond à "class Objet" [cite: 71]
    {
        // Attributs [cite: 73]
        private int id_personnel;
        private string grade, prenom, nom, service, fonction;

        // Constructeur avec arguments [cite: 74]
        public Participant(int id, string g, string p, string n, string s, string f)
        {
            this.id_personnel = id;
            this.grade = g;
            this.prenom = p;
            this.nom = n;
            this.service = s;
            this.fonction = f;
        }

        // Getters et Setters [cite: 75]
        
        public int ID_Personnel { get => id_personnel; set => id_personnel = value; }
        public string Nom { get => nom; set => nom = value; }
        public string Prenom { get => prenom; set => prenom = value; }
        public string Grade { get => grade; set => grade = value; }
        public string Service { get => service; set => service = value; }
        public string Fonction { get => fonction; set => fonction = value; }
        public bool Selection { get; set; } = false;


        // ToString() [cite: 76]
        public override string ToString()
        {
            return $"{Nom} {prenom} ({id_personnel})";
        }
    }
}

