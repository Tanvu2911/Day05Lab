namespace Day05Lab.Models
{
    public class Employee
    {
        public string id, fullname,gender ,email, status;
        public int phone;
        public double salary;
        public Employee(string id, int phone, double salary,string fullname, string gender , string email , string status )
        {
            this.id = id;
            this.phone = phone;
            this.salary = salary;
            this.fullname = fullname;
            this.gender = gender;
            this.email = email;
            this.status = status;   

        }
    }
}
