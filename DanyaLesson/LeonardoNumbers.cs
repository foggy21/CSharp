namespace DanyaLesson;

public class LeonardoNumbers
{
    private int _L0 = 1;
    private int _L1 = 1;
    
    private List<int> _numbers = new();

    public List<int> Numbers => _numbers;

    public LeonardoNumbers(int count)
    {
        while (_L0 <= count)
        {
            _numbers.Add(_L0);
            int Ln = _L0 + _L1 + 1;
            _L0 = _L1;
            _L1 = Ln;
        }
    }

    public void GetInfo()
    {
        Console.WriteLine("Длина списка леонардовых чисел = " + _numbers.Count);
        for (int i = 0; i < _numbers.Count; i++)
        {
            Console.WriteLine("Леонардово число " + i + " равно = " + _numbers[i]);
        }
        Console.WriteLine("---------------");
    }
}