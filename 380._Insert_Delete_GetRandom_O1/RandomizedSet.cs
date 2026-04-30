namespace _380._Insert_Delete_GetRandom_O1;

public class RandomizedSet {
    private Dictionary<int, int> _dict = new Dictionary<int, int>();
    private List<int> _arr = new List<int>();
    private Random _rand = new Random();

    public RandomizedSet() { }
    
    public bool Insert(int val) {
        var result = _dict.TryAdd(val, _arr.Count);
        if (result)
        {
            _arr.Add(val);
        }
        return result;
    }
    
    public bool Remove(int val) {
        var found = _dict.TryGetValue(val, out int value);
        if(found)
        {
            _arr[value] = _arr[_arr.Count - 1];
            _dict[_arr[value]] = value;
            _arr.RemoveAt(_arr.Count - 1);
            _dict.Remove(val);
        }

        return found;
    }
    
    public int GetRandom() {
        return _arr[_rand.Next(0, _arr.Count)];
    }
}

/**
 * Your RandomizedSet object will be instantiated and called as such:
 * RandomizedSet obj = new RandomizedSet();
 * bool param_1 = obj.Insert(val);
 * bool param_2 = obj.Remove(val);
 * int param_3 = obj.GetRandom();
 */