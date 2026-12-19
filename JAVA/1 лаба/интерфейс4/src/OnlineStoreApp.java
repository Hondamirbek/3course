import java.util.Scanner;

public class OnlineStoreApp {
    private DataStorage storage;
    private Scanner scanner;
    private boolean isRunning;
    
    public OnlineStoreApp() {
        storage = new DataStorage();
        scanner = new Scanner(System.in);
        isRunning = true;
    }

    public void SortProductsByPrice() {
        Category[] categories = storage.getCategories();
        java.util.List<Product> productList = new java.util.ArrayList<>();
        
        for (Category category : categories) {
            Product[] products = storage.getProductsByCategory(category.getId());
            for (Product product : products) {
                productList.add(product);
            }
        }

        //  ВОТ ТУТ ЗАМЕНА НА ЛЯМБДУ (вместо пузырька)
        java.util.Collections.sort(productList,
            (p1, p2) -> Double.compare(p1.getPrice(), p2.getPrice())
        );

        System.out.println("\n Товары, отсортированные по цене");
        for (Product product : productList) {
            System.out.println(product);
        }
    }

    public void start() {
        System.out.println("=== Добро пожаловать в интернет-магазин ===");
        
        while (isRunning) {
            printMenu();
            System.out.print("Выберите действие: ");
            int choice = readInt();
            
            MenuOption option = MenuOption.fromCode(choice);
            if (option == null) {
                System.out.println("Неверный выбор. Попробуйте снова.");
                continue;
            }
            
            processOption(option);
        }
        
        scanner.close();
        System.out.println("Спасибо за посещение! До свидания!");
    }
    
    private void printMenu() {
        System.out.println("\n--- Меню ---");
        MenuOption[] options = MenuOption.values();
        for (int i = 0; i < options.length; i++) {
            System.out.println(options[i].getCode() + ". " + options[i].getDescription());
        }
    }
    
    private void processOption(MenuOption option) {
        switch (option) {
            case LOGIN:
                login();
                break;
            case VIEW_CATEGORIES:
                viewCategories();
                break;
            case VIEW_PRODUCTS:
                viewProducts();
                break;
            case ADD_TO_CART:
                addToCart();
                break;
            case VIEW_CART:
                viewCart();
                break;
            case PURCHASE:
                purchase();
                break;
            case EXIT:
                isRunning = false;
                break;
        }
    }
    
    private void login() {
        if (storage.getCurrentUser() != null && storage.getCurrentUser().isAuthenticated()) {
            System.out.println("Вы уже авторизованы как " + storage.getCurrentUser().getLogin());
            return;
        }
        System.out.print("Введите логин: ");
        String login = scanner.nextLine();
        System.out.print("Введите пароль: ");
        String password = scanner.nextLine();
        
        User user = storage.authenticate(login, password);
        if (user != null) {
            System.out.println("Авторизация успешна! Добро пожаловать, " + login + "!");
        } else {
            System.out.println("Неверный логин или пароль!");
        }
    }
    
    private void viewCategories() {
        Category[] categories = storage.getCategories();
        System.out.println("\n Категории товаров");
        for (int i = 0; i < categories.length; i++) {
            System.out.println(categories[i]);
        }
    }
    
    private void viewProducts() {
        if (!checkAuthentication()) return;
        
        Category[] categories = storage.getCategories();

        SortProductsByPrice();

        System.out.println("\n Выберите категорию для просмотра товаров");
        for (int i = 0; i < categories.length; i++) {
            System.out.println(categories[i]);
        }
        System.out.println("0. Назад");
        
        System.out.print("Введите ID категории: ");
        int categoryId = readInt();
        
        if (categoryId == 0) {
            return;
        }
        
        Category selectedCategory = null;
        for (int i = 0; i < categories.length; i++) {
            if (categories[i].getId() == categoryId) {
                selectedCategory = categories[i];
                break;
            }
        }
        if (selectedCategory == null) {
            System.err.println("Категория не найдена!");
            return;
        }

        Product[] products = storage.getProductsByCategory(categoryId);
        if (products.length == 0) {
            System.out.println("В этой категории нет товаров.");
        } else {
            System.out.println("\n___" + selectedCategory + "___");
            for (int i = 0; i < products.length; i++) {
                System.out.println(products[i]);
            }
        }
    }
    
    private void addToCart() {
        if (!checkAuthentication()) return;
        
        Category[] categories = storage.getCategories();
        System.err.println("___Выберите категорию товара___");
        for (int i = 0; i < categories.length; i++) {
            System.out.println(categories[i]);
        }
        System.out.println("0 Назад");

        System.out.print("Введите ID товара: ");
        int categoryid = readInt();
        
        if (categoryid == 0) {
            return;
        }

        Category selectedCategory = null;
        for (int i = 0; i < categories.length; i++) {
            if(categories[i].getId() == categoryid){
                selectedCategory = categories[i];
                break;
            }
        }
        
        if (selectedCategory == null) {
            System.out.println("Категория не найдена!");
            return;
        }

        Product[] products = storage.getProductsByCategory(categoryid);
        System.out.println("___" + selectedCategory.getName() +"(доступно в скалде)___");
        for (int i = 0; i < products.length; i++) {
            System.out.println(products[i]);
        }

        System.out.println("Введите ID товара:");
        int productid = readInt();
        Product selectedProduct = null;

        for (int i = 0; i < products.length; i++) {
            if (products[i].getId() == productid) {
                selectedProduct = products[i];
                break;
            }
        }
        if (selectedProduct == null) {
            System.out.println("Товар таким ID не найдена в этой категрии!");
            return;
        }

        System.out.println("Введите количество: ");
        int quanty = readInt();
        if(quanty <= 0){
            System.out.println("Количество должно быть положительным числом");
            return;
        }

        boolean success = storage.addToCart(categoryid, productid, quanty);
        if (success) {
            System.out.println("Товар " + quanty + " шт добавлен в корзину!!!");
        } else{
            System.out.println("Недостаточно товара на складе!");
        }
    }

    private void viewCart() {
        if (!checkAuthentication()) return;
        
        CartItem[] cart = storage.getCurrentUserCart();
        if (cart.length == 0) {
            System.out.println("Ваша корзина пуста.");
            return;
        }
        
        System.out.println("\n Ваша корзина");
        double total = 0;
        for (int i = 0; i < cart.length; i++) {
            System.out.println(cart[i].getProduct().getName() +  " x" + cart[i].getQuantity() + 
            " = " + cart[i].getTotalPrice() + " руб.");
            total += cart[i].getTotalPrice();
        }
        System.out.println("Итого: " + total + " руб.");
    }
    
    private void purchase() {
        if (!checkAuthentication()) return;
        
        CartItem[] cart = storage.getCurrentUserCart();
        if (cart.length == 0) {
            System.out.println("Корзина пуста.");
            return;
        }
        
        viewCart();
        System.out.print("Подтвердите покупку (1 - да / 0 - нет): ");
        int confirm = readInt();
        
        if (confirm == 1) {
            storage.purchase();
            System.out.println("Покупка завершена!");
        } else {
            System.out.println("Отмена.");
        }
    }
    
    private boolean checkAuthentication() {
        if (storage.getCurrentUser() == null || !storage.getCurrentUser().isAuthenticated()) {
            System.out.println("Нужно авторизоваться!");
            return false;
        }
        return true;
    }
    
    private int readInt() {
        while (true) {
            try {
                return Integer.parseInt(scanner.nextLine());
            } catch (NumberFormatException e) {
                System.out.print("Введите число: ");
            }
        }
    }
    
    public static void main(String[] args) {
        OnlineStoreApp app = new OnlineStoreApp();
        app.start();
    }
}