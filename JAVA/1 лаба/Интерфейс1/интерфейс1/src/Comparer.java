import java.util.Comparator;

public class Comparer implements Comparator<AudioPlayer> {
    @Override
    public int compare(AudioPlayer p1, AudioPlayer p2) {
        return p1.getCurrentTrack().compareTo(p2.getCurrentTrack());
    }
}