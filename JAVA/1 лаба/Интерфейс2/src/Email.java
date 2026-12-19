public class Email  extends Document {
    String recipient;
    String sender;

    @Override
    public void print() {
        System.out.println("Title: " + title);
        System.out.println("Author: " + author);
        System.out.println("Sender: " + sender);
        System.out.println("Recipient: " + recipient);
    }
}
