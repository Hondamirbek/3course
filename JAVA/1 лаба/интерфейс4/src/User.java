public class User {
    private String login;
    private String password;
    private boolean isAuthenticated;
    
    public User(String login, String password) {
        this.login = login;
        this.password = password;
        this.isAuthenticated = false;
    }
    
    public String getLogin() { return login; }
    public String getPassword() { return password; }
    public boolean isAuthenticated() { return isAuthenticated; }
    public void setAuthenticated(boolean authenticated) { isAuthenticated = authenticated; }
}