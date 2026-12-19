import java.util.HashSet;
import java.util.Set;

public class WordsWithL {
    public static void main(String[] args) {

        Set<String> wordsSet = new HashSet<>();
        
        wordsSet.add("Лев");
        wordsSet.add("Лиса");
        wordsSet.add("Лось");
        wordsSet.add("Лама");
        wordsSet.add("Ласточка");
        wordsSet.add("Лебедь");
        wordsSet.add("Лягушка");
        wordsSet.add("Лошадь");
        wordsSet.add("Ласка");
        wordsSet.add("Лемур");
        wordsSet.add("Леопард");
        wordsSet.add("Ленивец");
        wordsSet.add("Лань");
        wordsSet.add("Лосось");
        wordsSet.add("Луна");
        wordsSet.add("Лампа");
        wordsSet.add("Лодка");
        wordsSet.add("Лук");
        wordsSet.add("Лимон");
        wordsSet.add("Ландыш");
        wordsSet.add("андыш");
        

        System.out.println("Множество слов на букву 'Л' (размер: " + wordsSet.size() + "):");        

        for (String word : wordsSet) {
            System.out.println(word);
        }
        
       boolean allStartWithL = true;

        for (String word : wordsSet) {
            if (!word.startsWith("Л")) {
                allStartWithL = false;
                break;
            }
        }

        System.out.println("\nПроверка: все слова начинаются с Л - " + allStartWithL);
    }
}
