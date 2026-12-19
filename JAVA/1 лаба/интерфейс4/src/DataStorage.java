public class DataStorage {
    private User[] users;
    private Category[] categories;
    private CartItem[][] userCarts;
    private int[] cartSizes; 
    private User currentUser;
    private int currentUserIndex;
    
    public DataStorage() {
        initializeData();
    }
    
    private void initializeData() {
        users = new User[3];
        users[0] = new User("user1", "pass1");
        users[1] = new User("user2", "pass2");
        users[2] = new User("admin", "admin");
        
        Product[] electroniProducts = new Product[2];
        electroniProducts[0] = new electronicsproduct(1, "Смартфон", 25000, 12, 20);
        electroniProducts[0] = new electronicsproduct(2, "Ноутбук", 50000, 12, 20);

        Product[] bProducts = new Product[2];
        bProducts[0] = new bookproduct(1,"Java для начинающих",1500,"Шилдт", 500, 50);
        bProducts[0] = new bookproduct(1,"Преступление и наказание",1500,"Толстой", 500, 50);

        Product[] clProducts = new Product[2];
        clProducts[0] = new clothingproduct(1,"Футболка", 1000, "xl", "Хлопок", 50);
        clProducts[0] = new clothingproduct(1,"Шорты", 1000, "xl", "Хлопок", 50);
        
        categories = new Category[3];
        categories[0] = new Category(1, "Электроника",electroniProducts);
        categories[1] = new Category(2, "Книги",bProducts);
        categories[2] = new Category(3, "Одежда",clProducts);
        

        
        userCarts = new CartItem[users.length][10];
        cartSizes = new int[users.length];
        for (int i = 0; i < cartSizes.length; i++) {
            cartSizes[i] = 0;
        }
        
        currentUserIndex = -1;
    }
    
    public User authenticate(String login, String password) {
        for (int i = 0; i < users.length; i++) {
            if (users[i].getLogin().equals(login) && users[i].getPassword().equals(password)) {
                users[i].setAuthenticated(true);
                currentUser = users[i];
                currentUserIndex = i;
                return users[i];
            }
        }
        return null;
    }
    
    public Category[] getCategories() {
        return categories;
    }
    
    public Product[] getProductsByCategory(int categoryId) {
        for (int i = 0; i < categories.length; i++) {
            if (categories[i].getId() == categoryId) {
                return categories[i].geProducts();
            }
        }
        return new Product[0];
    }
    
    public Product getProductById(int categoryid, int productId) {
        Product[] products = getProductsByCategory(categoryid);
        for (int i = 0; i < products.length; i++) {
            if (products[i].getId() == productId) {
                return products[i];
            }
        }
        return null;
    }
    
    public boolean checkAvailbility(int categoryid, int productid, int requestQuantity){
        Product[] products = getProductsByCategory(categoryid);
        for (int i = 0; i < products.length; i++) {
            if (products[i].getId() == productid) {
                if (products[i] instanceof electronicsproduct) {
                    return ((electronicsproduct)products[i]).getquantity() >= requestQuantity;
                }
                else if (products[i] instanceof bookproduct) {
                    return ((bookproduct)products[i]).getquantity() >= requestQuantity;
                }
                else if (products[i] instanceof clothingproduct) {
                    return ((clothingproduct)products[i]).getquantity() >= requestQuantity;
                }
            }
        }
        return false;
    }

    public boolean decreaseStock(int categoryid, int productid, int quantity){
        for (int i = 0; i < categories.length; i++) {
            if (categories[i].getId() == categoryid) {
                int currentquantity = categories[i].getProductQuantity(productid);
                if (currentquantity >= quantity) {
                    categories[i].updateProductQuanity(productid, currentquantity - quantity);
                    return true;
                }
            }
        }
        return false;
    }

    public boolean addToCart(int categoryid,int productid, int quantity) {
        if (currentUserIndex == -1) return false;

        if (!checkAvailbility(categoryid, productid, quantity)) {
            return false;
        }

        Product product = getProductById(categoryid, productid);
        if (product == null) {
            return false;
        }

        for (int i = 0; i < cartSizes[currentUserIndex]; i++) {
            CartItem item = userCarts[currentUserIndex][i];
            if (item.getProduct().getId() == productid) {
                item.setQuantity(item.getQuantity() + quantity);
                decreaseStock(categoryid, productid, quantity);
                return true;
            }
        }

        if (cartSizes[currentUserIndex] < 10) {
            userCarts[currentUserIndex][cartSizes[currentUserIndex]] = 
                new CartItem(product, quantity);
            cartSizes[currentUserIndex]++;
            decreaseStock(categoryid, productid, quantity);
            return true;
        }
        return false;
    }
    
    public boolean removeFromCart(int categoryid, int productid, int quantity){
        if (currentUserIndex == -1) {
            return false;
        }

        for (int i = 0; i < cartSizes[currentUserIndex]; i++) {
            CartItem item = userCarts[currentUserIndex][i];
            if (item.getProduct().getId() > productid) {
                if (item.getQuantity() > quantity) {
                    item.setQuantity(item.getQuantity() - quantity);
                }
                else {
                    for (int j = 0; j < cartSizes[currentUserIndex] - 1; j++) {
                        userCarts[currentUserIndex][j] = userCarts[currentUserIndex][j + 1];
                    }
                    cartSizes[currentUserIndex]--;
                }
                for (int j = 0; j < cartSizes.length; j++) {
                    if (categories[j].getId() == categoryid) {
                        int currentQuantity = categories[j].getProductQuantity(productid);
                        categories[j].updateProductQuanity(productid, currentQuantity + quantity);
                        break;
                    }
                }
                return true;
            }
        }
        return false;
    }

    public CartItem[] getCurrentUserCart(){
        if(currentUserIndex == -1) return new CartItem[0];

        CartItem[] cart = new CartItem[cartSizes[currentUserIndex]];
        for (int i = 0; i < cartSizes[currentUserIndex]; i++) {
            cart[i] = userCarts[currentUserIndex][i];
        }
        return cart;
    }
    
    public boolean purchase() {
        if (currentUserIndex == -1) return false;
        
        if (cartSizes[currentUserIndex] == 0) return false;
        
        double total = 0;
        for (int i = 0; i < cartSizes[currentUserIndex]; i++) {
            total += userCarts[currentUserIndex][i].getTotalPrice();
        }
        
        System.out.println("Покупка совершена! Сумма: " + total + " руб.");
        cartSizes[currentUserIndex] = 0;
        return true;
    }
    
    public User getCurrentUser() {
        return currentUser;
    }
    
    public void logout() {
        if (currentUser != null) {
            currentUser.setAuthenticated(false);
            currentUser = null;
            currentUserIndex = -1;
        }
    }
}