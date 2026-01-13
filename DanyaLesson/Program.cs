using DanyaLesson;

Random _random = new Random();

const int MIN_LENGHT = 10;
const int MAX_LENGHT = 100;

const int MIN_ELEMENT = 10;
const int MAX_ELEMENT = 500;

int[] _heap = new int[_random.Next(MIN_LENGHT, MAX_LENGHT)];

for (int i = 0; i < _heap.Length; i++)
{
    _heap[i] = _random.Next(MIN_ELEMENT, MAX_ELEMENT);
}

SmoothSort smoothSort = new SmoothSort(_heap);

_heap = smoothSort.Sort();