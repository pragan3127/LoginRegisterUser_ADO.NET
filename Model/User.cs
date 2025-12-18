using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Login_By_using_ADO_.NET.Model
{
    public class User
    {
        public int Id { get; set; }
        public string Full_Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public override string ToString()
        {
            return $"User  [ Id: {Id}, Full_Name: {Full_Name}, Email: {Email} ]";
        }
    }
}
