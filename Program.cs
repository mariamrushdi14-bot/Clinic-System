using System.Collections;
using System.Collections.Generic;

namespace Clinic_Triage_system
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ClinicSystem clinic = new ClinicSystem();
            clinic.Arrive(12, "Mohmmed", 1);
            clinic.Arrive(13, "Mosa", 2);
            clinic.Arrive(14, "Mazen", 3);
            clinic.Arrive(15, "Fatma", 4);
            clinic.PrintState();
            clinic.lookUp(12);
            clinic.GetPatient();
            
            clinic.PrintState();
            clinic.undo();

            

        }
    }
}

public class TriageResult<T>
{
    public T ID { get; set; }
    public int Priorty {  get; set; }
    public TriageResult(T Id , int priorty)
    {
        ID = Id;
        Priorty = priorty;
    }

}
    public class PatientsList : IEnumerable
    {
        List<int> ids=new List<int>();
        Dictionary<int,string> patients=new Dictionary<int,string>();
        public void Add(int id , string name)
    {
        ids.Add(id);
        patients[id] = name;
    }
    public void remove(int id)
    {
        ids.Remove(id);
        patients.Remove(id);
    }
    public string this[int id]
    {
        get
        {
            if (patients.ContainsKey(id))

                return patients[id];
            return "patient is not  found";

        }
    }

        public IEnumerator GetEnumerator()
        {
            return new PatientIENIMERTOR(ids,patients);
        }
    }
public class PatientIENIMERTOR : IEnumerator
{
    List<int> ids ;
    Dictionary<int, string> patients;
    int position = -1;
    private object get;

    public PatientIENIMERTOR(List<int>ids, Dictionary <int,string>patients)
    {
        this.ids = ids;
        this.patients = patients;
    }

    public object Current
    {
        get{ return ids[position]; }
    }

    public bool MoveNext()
    {
        position++;
        if (position<ids.Count)
        {
            return true;
        }
        return false;
    }

    public void Reset()
    {
        position=-1;
    }
}
public class ClinicSystem
{
    PatientsList list=new PatientsList();
    Queue<int> waitingQueue = new Queue<int>();
    Stack<string> action = new Stack<string>();
    public TriageResult<int> Arrive(int id, string name, int priorty)
    {
        list.Add(id, name);
        waitingQueue.Enqueue(id);
        action.Push($"Added:{id}");
        return new TriageResult<int> (id, priorty );

    }
    public (int id, string name) GetPatient()
    {
        if (waitingQueue.Count == 0)
            return (0, "No Patient");


        int id = waitingQueue.Dequeue();
        string namE = list[id];
        list.remove(id);
        action.Push($"processd:{id}");
       
        Console.WriteLine($"ID is : {id} and the name of Patient is : {namE}");
         return (id, namE);

    }
    public void undo()
    {
        if (action.Count == 0)
        {
            Console.WriteLine("No Undo");
            return;
        }
        string lastAction=action.Pop();
        string[] part = lastAction.Split(':');
        string actiontype=part[0];
        int id=int.Parse(part[1]);
        if (actiontype == "Added")
        {
            list.remove (id);
        }
        else if (actiontype == "processd")
        {
            Console.WriteLine("No Undo");

        }
    }
    public void lookUp(int id)
    {
        Console.WriteLine($"LookUp ID {id}  {list[id]}");
    }
    public void PrintState()
    {
        Console.WriteLine("----- Current Patient -------");
        foreach (int id in list)
        {
            Console.WriteLine($"ID : {id} Name: {list[id]}");
        }
        Console.WriteLine("Waiting Count :" + waitingQueue.Count);
        Console.WriteLine("-----------------------------------------------------------------");
    }
}