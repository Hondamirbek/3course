class Event {
    long timestamp;
    String data;

    public Event(long timestamp, String data) {
        this.timestamp = timestamp;
        this.data = data;
    }

    public long getTimestamp() { return timestamp; }
    public String getData() { return data; }
}