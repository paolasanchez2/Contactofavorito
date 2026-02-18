using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace appTestPOO
{
  internal class Contacto : Persona
  {
    //Atributos
    private string telefono;
    private string email;
    //Getters y Setters
    public string Telefono
    {
      get { return telefono; }
      set { telefono = value; }
    }
    public string Email
    {
      get { return email; }
      set { email = value; }
    }
        public bool EsFavorito { get; set; } = false;

        //Constructor
        public Contacto() : base()
    {
      telefono = "";
      email = "";
    }
    public Contacto(string nombre, string telefono, string email, DateTime fechaNacimiento) : base(nombre, fechaNacimiento)
    {
      this.telefono = telefono;
      this.email = email;
    }
    //Metodos
    public override string ToString()
    {
      return $"{base.ToString()} Teléfono: {telefono}, Email: {email}";
    }
  }
}
