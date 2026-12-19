public abstract class AudioPlayer implements Playeble {
   
    protected String currentTrack;

    public AudioPlayer(String currentTrack) {
        this.currentTrack = currentTrack;
    }

    public String getCurrentTrack() {
        return currentTrack;
    }
    

    @Override
    public void pause() {
        System.out.println("Pausing track " + currentTrack);
    }

    @Override
    public void stop() {
        System.out.println("Stopping track " + currentTrack);
    }

    @Override
    public abstract void play();
    
}
