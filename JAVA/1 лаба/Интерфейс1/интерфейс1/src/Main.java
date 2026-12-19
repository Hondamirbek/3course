public class Main {
    public static void main(String[] args) {
        AudioPlayer mp3Player = new MP3Player("Song2.mp3");
        AudioPlayer wavPlayer = new WAVPlayer("Song6.wav");

        AudioPlayer[]  audioPlayers = {mp3Player, wavPlayer, new MP3Player("Song1.mp3"), new WAVPlayer("Song4.wav")};
        
        for (AudioPlayer player : audioPlayers) {
            player.play();
            player.pause();
            player.stop();
        }

        // for(int i = 0; i < audioPlayers.length - 1; i++) {
        //     for(int j = 0; j < audioPlayers.length - i -1; j++) {

        //         char c = audioPlayers[j].getCurrentTrack().charAt(0);
        //         char c1 = audioPlayers[j+1].getCurrentTrack().charAt(0);
                
        //         if(c > c1) {
        //             AudioPlayer temp = audioPlayers[j];
        //             audioPlayers[j] = audioPlayers[j+1];
        //             audioPlayers[j+1] = temp;
        //         }
        //     }
        // }

        for(int i = 0; i < audioPlayers.length - 1; i++) {
            for(int j = 0; j < audioPlayers.length - i -1; j++) {
                if(audioPlayers[j].getCurrentTrack().compareTo(audioPlayers[j+1].getCurrentTrack()) > 0) {
                    AudioPlayer temp = audioPlayers[j];
                    audioPlayers[j] = audioPlayers[j+1];
                    audioPlayers[j+1] = temp;
                }
            }
        }

        for(AudioPlayer player : audioPlayers) {
            if(player.getCurrentTrack().equals("ASong1.mp3")) {
                System.out.println("Found ASong1.mp3");
            }

        }
        System.out.println("\nSorted Audio Players:");
        for (AudioPlayer player : audioPlayers) {
            System.out.println(player.getClass() + ": " + player.getCurrentTrack());
        }

        wavPlayer.play();
        wavPlayer.pause();
        wavPlayer.stop();
    }
}
