namespace SchoolManagementSystem
{       

        public  class Student
        {
                // 这样写，C# 会在后台自动帮你创建一个私有变量
                public string Name { get; set; }
                public int Age { get; set; }
                public string Id { get; private set; }
                // Constructor
                public Student(string name, int age)
                {
                Name = name;
                Age = age;
                Id = DateTime.Now.Ticks.ToString();
                }
                // Properties
                public string GetDetails()
                {
                return $"Name: {Name}, Age: {Age}, Student ID: {Id}";
                }
        }
}