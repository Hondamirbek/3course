public class Main {
    public static void main(String[] args) {
        Email email = new Email();
        email.title = "Meeting Reminder";
        email.author = "John Doe";
        email.sender = "jane.doe@example.com";
        email.recipient = "john.doe@example.com";
        email.print();

        Report report = new Report();
        report.title = "Project Report";
        report.author = "Jane Smith";
        report.numberofPages = 15;
        report.print();
        
        System.out.println("\nUsing Document:");

        Document document = new Email();
        ((Email) document).title = "Meeting Reminder";
        ((Email) document).author = "John Doe";  
        document.print();
        Document document1 = new Report();
        ((Report) document1).title = "Project Report";
        ((Report) document1).author = "Jane Smith";
        document1.print();
    }
}