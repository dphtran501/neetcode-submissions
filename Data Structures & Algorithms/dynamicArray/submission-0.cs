public class DynamicArray {
    
    int[] array;
    int length;
    int cap;
    
    public DynamicArray(int capacity) {
        array = new int[capacity];
        length = 0;
        cap = capacity;
    }

    public int Get(int i) {
        return array[i];
    }

    public void Set(int i, int n) {
        array[i] = n;
    }

    public void PushBack(int n) {
        if (length == cap)
            Resize();

        array[length++] = n;
    }

    public int PopBack() {
        return array[--length];
    }

    private void Resize() {
        int[] newArray = new int[cap * 2];
        for (int i = 0; i < length; i++){
            newArray[i] = array[i];
        }

        array = newArray;
        cap += cap;
    }

    public int GetSize() {
        return length;
    }

    public int GetCapacity() {
        return cap;
    }
}
