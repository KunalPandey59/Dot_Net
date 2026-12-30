using _29DemoCompanyAttrLib;

namespace _30Demo_EmpLib
{
    [Serializable]
    [Company(CompanyName = "BVS")]
    public class Emp
    {
        private int _Id;
        private string _Name;
        private string _Address;

        [Developer(DeveloperName = "Kunal")]
        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }

        [Developer(DeveloperName = "Vishal")]
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        [Developer(DeveloperName = "Nihal")]
        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

    }
}