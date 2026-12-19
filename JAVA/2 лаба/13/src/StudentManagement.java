import java.util.*;

public class StudentManagement {
    
    public static void main(String[] args) {
        // Создаем коллекцию студентов
        List<Student> students = new ArrayList<>();
        
        // Добавляем студентов с оценками
        addStudents(students);
        
        System.out.println("ИСХОДНЫЙ СПИСОК СТУДЕНТОВ");
        printAllStudents(students);
        
        processStudents(students);
        
        System.out.println("СПИСОК ПОСЛЕ ОБРАБОТКИ");
        printAllStudents(students);
        
        System.out.println("ТЕСТИРОВАНИЕ МЕТОДА printStudents()");
        
        printStudents(students, 2);
        printStudents(students, 3);
        printStudents(students, 4);
        printStudents(students, 5);
    }
    

    public static void addStudents(List<Student> students) {
        Student s1 = new Student("Иванов Иван", "Группа А", 2);
        s1.addGrade("Математика", 5);
        s1.addGrade("Физика", 4);
        s1.addGrade("Программирование", 5);
        s1.addGrade("Английский", 4);
        students.add(s1);
        
        Student s2 = new Student("Петров Петр", "Группа А", 2);
        s2.addGrade("Математика", 3);
        s2.addGrade("Физика", 3);
        s2.addGrade("Программирование", 4);
        s2.addGrade("Английский", 3);
        students.add(s2);
        
        Student s3 = new Student("Сидорова Анна", "Группа Б", 3);
        s3.addGrade("Математика", 5);
        s3.addGrade("Физика", 5);
        s3.addGrade("Программирование", 5);
        s3.addGrade("Английский", 5);
        students.add(s3);
        
        Student s4 = new Student("Козлов Дмитрий", "Группа Б", 3);
        s4.addGrade("Математика", 2);
        s4.addGrade("Физика", 3);
        s4.addGrade("Программирование", 2);
        s4.addGrade("Английский", 3);
        students.add(s4);
        
        Student s5 = new Student("Смирнова Елена", "Группа В", 1);
        s5.addGrade("Математика", 4);
        s5.addGrade("Физика", 4);
        s5.addGrade("Программирование", 5);
        s5.addGrade("Английский", 4);
        students.add(s5);
        
        Student s6 = new Student("Морозов Алексей", "Группа В", 1);
        s6.addGrade("Математика", 3);
        s6.addGrade("Физика", 3);
        s6.addGrade("Программирование", 3);
        s6.addGrade("Английский", 4);
        students.add(s6);
        
        Student s7 = new Student("Волкова Татьяна", "Группа Г", 2);
        s7.addGrade("Математика", 2);
        s7.addGrade("Физика", 2);
        s7.addGrade("Программирование", 3);
        s7.addGrade("Английский", 2);
        students.add(s7);
        
        Student s8 = new Student("Новиков Андрей", "Группа Г", 4);
        s8.addGrade("Математика", 5);
        s8.addGrade("Физика", 5);
        s8.addGrade("Программирование", 5);
        s8.addGrade("Английский", 5);
        students.add(s8);
    }
    

    public static void processStudents(List<Student> students) {
        System.out.println("ОБРАБОТКА СТУДЕНТОВ");
        
        Iterator<Student> iterator = students.iterator();
        int removedCount = 0;
        int promotedCount = 0;
        
        while (iterator.hasNext()) {
            Student student = iterator.next();
            double avgGrade = student.getAverageGrade();
            
            System.out.printf("Студент: %-15s | Средний балл: %.2f | Курс: %d -> ", 
                    student.getName(), avgGrade, student.getCourse());
            
            if (avgGrade < 3.0) {
                // Удаляем студента
                iterator.remove();
                removedCount++;
                System.out.println("УДАЛЕН (низкий балл)");
            } else {
                // Переводим на следующий курс
                int newCourse = student.getCourse() + 1;
                student.setCourse(newCourse);
                promotedCount++;
                System.out.printf("ПЕРЕВЕДЕН на %d курс%n", newCourse);
            }
        }
        
        System.out.println("\nИТОГИ ОБРАБОТКИ:");
        System.out.println("  Удалено студентов (средний балл < 3): " + removedCount);
        System.out.println("  Переведено на следующий курс: " + promotedCount);
    }
    
    public static void printStudents(List<Student> students, int course) {
        System.out.println("\n--- Студенты " + course + " курса ---");
        
        boolean found = false;
        int count = 0;
        
        for (Student student : students) {
            if (student.getCourse() == course) {
                System.out.println("  " + student.getName() + " (группа " + student.getGroup() + ")");
                found = true;
                count++;
            }
        }
        
        if (!found) {
            System.out.println("  Нет студентов на " + course + " курсе");
        } else {
            System.out.println("  Всего: " + count + " студентов(а)");
        }
    }
    
    public static void printAllStudents(List<Student> students) {
        if (students.isEmpty()) {
            System.out.println("Список студентов пуст");
            return;
        }
        
        System.out.println("Всего студентов: " + students.size());
        System.out.println();
        
        Map<Integer, List<Student>> byCourse = new TreeMap<>();
        for (Student s : students) {
            byCourse.computeIfAbsent(s.getCourse(), k -> new ArrayList<>()).add(s);
        }
        
        for (Map.Entry<Integer, List<Student>> entry : byCourse.entrySet()) {
            System.out.println("--- " + entry.getKey() + " КУРС ---");
            for (Student s : entry.getValue()) {
                System.out.printf("  %-20s | Группа: %-8s | Средний балл: %.2f%n",
                        s.getName(), s.getGroup(), s.getAverageGrade());
            }
            System.out.println();
        }
    }
}

