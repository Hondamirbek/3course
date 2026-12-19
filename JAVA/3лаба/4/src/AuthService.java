import java.util.*;

class AuthService {
    private List<User> users = new ArrayList<>();

    public AuthService() {
        users.add(new User("admin", "123"));
    }

    public boolean login(String login, String password) {
        return users.stream()
                .anyMatch(u -> u.getLogin().equals(login) && u.getPassword().equals(password));                     
    }
}