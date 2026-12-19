public enum MenuOption {
    LOGIN(1, "Аутентификация"),
    VIEW_CATEGORIES(2, "Просмотр каталогов"),
    VIEW_PRODUCTS(3, "Просмотр товаров в каталоге"),
    ADD_TO_CART(4, "Добавить товар в корзину"),
    VIEW_CART(5, "Просмотр корзины"),
    PURCHASE(6, "Совершить покупку"),
    EXIT(0, "Выход");
    
    private int code;
    private String description;
    
    MenuOption(int code, String description) {
        this.code = code;
        this.description = description;
    }
    
    public int getCode() { return code; }
    public String getDescription() { return description; }
    
    public static MenuOption fromCode(int code) {
        for (MenuOption option : values()) {
            if (option.code == code) {
                return option;
            }
        }
        return null;
    }
}