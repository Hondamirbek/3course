public class Employee {

    protected String name;
    protected int employeeId;
    protected double salary;

    public Employee(String name, int employeeId, double salary) {
        this.name = name;
        this.employeeId = employeeId;
        this.salary = salary;
    }

    public double calculateBonus() {
        return 0.0;
    }

    public void Info_Otb() {
        System.out.println("Имя: " + name);
        System.out.println("ID сотрудника: " + employeeId);
        System.out.println("Зарплата: " + salary);
    }

}