namespace DanyaLesson;

public class SmoothSort
{
    private LeonardoNumbers _leonardo;
    private int[] _heap;
    private List<int> _ordersOfHeaps = new();

    public SmoothSort(int[] heap)
    {
        _leonardo = CreateLeonardoNumbers(heap.Length);
        _heap = heap;
        
        GetInfoAboutHeap();
        _leonardo.GetInfo();
    }
    
    private LeonardoNumbers CreateLeonardoNumbers(int length)
    {
        LeonardoNumbers leonardo = new LeonardoNumbers(length);
        return leonardo;
    }

    private void GetInfoAboutHeap()
    {
        Console.WriteLine("Длина массива = " + _heap.Length);

        for (int i = 0; i < _heap.Length; i++)
        {
            Console.WriteLine(_heap[i] + "; i = " + i);
        }

        Console.WriteLine("----------------");
    }

    public int[] Sort()
    {
        CreateLeonardoHeap();
        ExtractLeonardoHeap();
        GetInfoAboutHeap();
        return _heap;
    }

    private void CreateLeonardoHeap()
    {
        
        for (int i = 0; i < _heap.Length; i++)
        {
            if (_ordersOfHeaps.Count >= 2 && _ordersOfHeaps[^2] == _ordersOfHeaps[^1] + 1)
            {
                _ordersOfHeaps.RemoveAt(_ordersOfHeaps.Count - 1);
                _ordersOfHeaps[^1]++;
            }
            else
            {
                _ordersOfHeaps.Add(_ordersOfHeaps is [.., 1] ? 0 : 1);
            }
            RestoreHeap(i);
        }
    }

    private void ExtractLeonardoHeap()
    {
        for (int i = _heap.Length - 1; i >= 0; i--)
        {
            if (_ordersOfHeaps[^1] < 2)
            {
                _ordersOfHeaps.RemoveAt(_ordersOfHeaps.Count - 1);
            }
            else
            {
                int order = _ordersOfHeaps[^1];
                _ordersOfHeaps.RemoveAt(_ordersOfHeaps.Count - 1);
                int rightChildIndex = i - 1;
                int rightChildOrder = order - 2;
                int leftChildIndex = rightChildIndex - _leonardo.Numbers[order - 2];
                int leftChildOrder = order - 1;
                _ordersOfHeaps.Add(leftChildOrder);
                RestoreHeap(leftChildIndex);
                _ordersOfHeaps.Add(rightChildOrder);
                RestoreHeap(rightChildIndex);
            }
        }
    }

    private void RestoreHeap(int index)
    {
        int currentIndexOrder = _ordersOfHeaps.Count - 1;
        int order = _ordersOfHeaps[currentIndexOrder];

        while (currentIndexOrder > 0)
        {
            int leftIndex = index - _leonardo.Numbers[order];
            if (_heap[leftIndex] > _heap[index])
            {
                if (order >= 2)
                {
                    int rightChildIndex = index - 1;
                    int leftChildIndex = rightChildIndex - _leonardo.Numbers[order - 2];

                    if (_heap[rightChildIndex] > _heap[leftIndex] ||
                        _heap[leftChildIndex] > _heap[leftIndex])
                    {
                        break;
                    }
                }
                
                (_heap[index], _heap[leftIndex]) = (_heap[leftIndex], _heap[index]);

                index = leftIndex;
                order = _ordersOfHeaps[--currentIndexOrder];
            }
            else
            {
                break;
            }
        }
        
        while (order >= 2)
        {
            int rightChildIndex = index - 1;
            int leftChildIndex = rightChildIndex - _leonardo.Numbers[order - 2];

            int maxIndex = index;

            if (_heap[leftChildIndex] > _heap[maxIndex])
            {
                maxIndex = leftChildIndex;
            }

            if (_heap[rightChildIndex] > _heap[maxIndex])
            {
                maxIndex = rightChildIndex;
            }

            if (maxIndex == index)
            {
                break;
            }

            (_heap[index], _heap[maxIndex]) = (_heap[maxIndex], _heap[index]);

            index = maxIndex;

            if (maxIndex == rightChildIndex)
            {
                order -= 2;
            }
            else
            {
                order--;
            }
        }
    }
}