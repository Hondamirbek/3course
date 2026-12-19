public class Student {

    private String name;
    private int id;
    private String major;
    private double GPA;

    public Student(String name, int id, String major, double GPA) {
        this.name = name;
        this.id = id;
        this.major = major;
        this.GPA = GPA;
    }
    
    public Student() {
        this.name = "Алеша Петров";
        this.id = 12366;
        this.major = "Физика";
        this.GPA = 4.0;
    }

    public String getName() {
        return name;
    }
    public void setName(String name) {
        this.name = name;
    }

    public int getId() {
        return id;
    }
    public void setId(int id) {
        this.id = id;
    }

    public String getMajor() {
        return major;
    }
    public void setMajor(String major) {
        this.major = major;
    }

    public double getGPA() {
        return GPA;
    }   
    public void setGPA(double GPA) {
        this.GPA = GPA;
    }

    public boolean isHonorStudent() {
        return GPA >= 3.5;
    }

    public void main(String[] args) {
        
        Student student1 = new Student("Алексей Петров", 12345, "Компьютерные науки", 3.8);
        Student student2 = new Student("Мария Иванова", 67890, "Математика", 3.2);
        Student student3 = new Student();
        System.out.println("Является ли студент " + student1.getName() + " отличником? " + student1.isHonorStudent());
        System.out.println("Является ли студент " + student2.getName() + " отличником? " + student2.isHonorStudent());
        System.out.println("Является ли студент " + student3.getName() + " отличником? " + student3.isHonorStudent());
        
        Student [] students = {student1, student2, student3};
        
        for (Student student : students) {
            System.out.println("Студент: " + student.getName() + ", ID: " + student.getId() + ", Специальность: " + student.getMajor() + ", GPA: " + student.getGPA());
            }

        student3.setName("Сергей Сидоров");
        student3.setGPA(3.6);
        System.out.println(student3.getName() + " является ли отличником? " + student3.isHonorStudent());
    }
}

