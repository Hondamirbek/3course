public class Report extends Document {
    int numberofPages;

    @Override
    public void print() {
        System.out.println("Title: " + title);
        System.out.println("Author: " + author);
        System.out.println("Pages: " + numberofPages + " pages");
    }
    
}
