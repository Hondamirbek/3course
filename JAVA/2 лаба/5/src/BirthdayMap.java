import java.text.DateFormat;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.*;

public class BirthdayMap {
    public static void main(String[] args) throws ParseException {
        Map<String, Date> birthdayMap = new HashMap<>();

        DateFormat format = new SimpleDateFormat("dd.MM.yyyy");
        
        birthdayMap.put("Иванов", format.parse("15.03.1990"));
        birthdayMap.put("Петров", format.parse("22.07.1985"));
        birthdayMap.put("Сидоров", format.parse("10.01.1995")); 
        birthdayMap.put("Козлов", format.parse("05.08.2000"));  
        birthdayMap.put("Смирнов", format.parse("30.06.1988")); 
        birthdayMap.put("Кузнецов", format.parse("12.09.1992"));
        birthdayMap.put("Попов", format.parse("18.11.1983"));   
        birthdayMap.put("Васильев", format.parse("25.12.1979")); 
        birthdayMap.put("Зайцев", format.parse("07.04.1998"));  
        birthdayMap.put("Соколов", format.parse("19.02.1987"));  
        

        System.out.println("ИСХОДНЫЙ СЛОВАРЬ (все люди):");
        printBirthdayMap(birthdayMap);
        
        removeSummerBorn(birthdayMap);
        
        System.out.println("\nСЛОВАРЬ ПОСЛЕ УДАЛЕНИЯ ЛЕТНИХ ИМЕНИННИКОВ:");
        printBirthdayMap(birthdayMap);
    }
    
    public static void removeSummerBorn(Map<String, Date> map) {
        Iterator<Map.Entry<String, Date>> iterator = map.entrySet().iterator();
        
        while (iterator.hasNext()) {
            Map.Entry<String, Date> entry = iterator.next();
            Date birthDate = entry.getValue();
            
            if (isSummer(birthDate)) {
                iterator.remove();
                System.out.println("  Удален: " + entry.getKey() + " (родился летом)");
            }
        }
    }
    
    public static boolean isSummer(Date date) {
        Calendar calendar = Calendar.getInstance();
        calendar.setTime(date);
        
        int month = calendar.get(Calendar.MONTH);
        
        return month >= Calendar.JUNE && month <= Calendar.AUGUST;
    }
    public static void printBirthdayMap(Map<String, Date> map) {
        DateFormat format = new SimpleDateFormat("dd.MM.yyyy");
        
        for (Map.Entry<String, Date> entry : map.entrySet()) {
            System.out.println(entry.getKey() + " - " + format.format(entry.getValue()));
        }
        System.out.println("Всего записей: " + map.size());
    }
}