class ArrToys<T> {

    private T[] a;

    public ArrToys(T[] a){
        this.a = a;
    }
    public T[] getA() {
        return a;
    }
    public void setA(T[] a) {
        this.a = a;
    }
    public void printItems() {
        for (T item : a) {
            System.out.println(item);
        }
    }

    public T getItem(int index) {
        if (index >= 0 && index < a.length) {
            return a[index];
        }
        return null;
    }
    @Override
    public String toString(){
        return a.toString();
    }
}
