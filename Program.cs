Person[] students = new Person[3];
for (int i = 0; i <= 2; i++)
{
    Console.WriteLine("Введите адрес:");
    string Ad = Console.ReadLine();
    Console.WriteLine("Введите факультет:");
    string Fac = Console.ReadLine();
    students[i] = new Person(Ad, Fac);
    Console.WriteLine("Введите ФИО:");
    students[i].name = Console.ReadLine();
    Console.WriteLine("Введите дату поступления:");
    students[i].date = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Введите телефонный номер:");
    students[i].telnum = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Введите курс:");
    students[i].course = Convert.ToInt32(Console.ReadLine());
}
one(students);
two(students);
three(students);
void one(Person[] students)
{
    Console.WriteLine("Список студентов:");
    foreach(Person student in students)
    {
        Console.WriteLine(student.name);
    }
}
void two(Person[] students)
{
    Console.WriteLine("Введите нужный факультет:");
    string F = Console.ReadLine();
    Console.WriteLine($"Список студентов {F} факультета:");
    foreach (Person student in students)
    {
        if (student.faculty == F)
        { 
            Console.WriteLine(student.name); 
        } 
    }
}
void three(Person[] students)
{
    Console.WriteLine("Введите нужный год:");
    int D = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine($"Cписок студентов, поступивших после {D} года:");
    foreach (Person student in students)
    {
        if(student.date > D)
        { 
            Console.WriteLine(student.name);
        }
    }
}
class Person
{
    string Name{ get; set; }
    int Date{ get; set; }
    string Adress{  get; }  
    int Telnum{ get; set; }
    int Course{  get; set; }
    string Faculty{  get; }
    public Person(string Adress, string Faculty)
    {

        this.Adress = Adress;
        this.Faculty = Faculty;
    }        
    public string name
    {
        get
        {
            return this.Name;
        }
        set
        {
            this.Name = value;
        }
    }
    public int date
    { 
        get
        { 
            return this.Date; 
        }
        set
        {
            this.Date = value;
        }
    }    
    public string adress
    {
        get
        {
            return this.Adress;
        }
    }
    public int telnum
    {
        get
        {
            return this.Telnum;
        }
        set
        {
            this.Telnum = value;
        }
    }
    public int course
    {
        get
        {
            return this.Course;
        }
        set
        {
            this.Course = value;
        }
    }
    public string faculty
    {
        get
        {
            return this.Faculty;
        }
    }
}
