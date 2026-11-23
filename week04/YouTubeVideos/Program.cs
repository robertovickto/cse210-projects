using System;

class Program

{

    static void Main(string[] args)

    {

        Video firstVideo = new Video("The principle of Abstraction", "Roberto Vickto", 600);

        Comment fvComment1 = new Comment("@Vicky", "I really enjoyed this explanation.");

        Comment fvComment2 = new Comment("@Maryamu", "Gaskiya ni ban gane me kuke fadi a nan ba.");

        Comment fvComment3 = new Comment("@Allwell", "This video too long o, who go summarize am for me.");

        firstVideo.AddComment(fvComment1);

        firstVideo.AddComment(fvComment2);

        firstVideo.AddComment(fvComment3);

        Video secondVideo = new Video("How to record your screen on Windows", "Pheenix", 300);

        Comment svComment1 = new Comment("@user34567", "This didn't work on my PC, the information is not helpful at all.");

        Comment svComment2 = new Comment("@number1pcguy", "Thanks man, it worked for me on my first try.");

        Comment svComment3 = new Comment("@CarlosSilva_BR", "Muito obrigado! Finalmente consegui gravar minha tela.");

        secondVideo.AddComment(svComment1);

        secondVideo.AddComment(svComment2);

        secondVideo.AddComment(svComment3);

        Video thirdVideo = new Video("Did Wes Huff commit plagiarism?", "Dan McClellan", 3499);

        Comment tvComment1 = new Comment("@fclp67", "The experts are calling it the synoptic paper");

        Comment tvComment2 = new Comment("@wfd2012", "I'm pretty sure Dan just put more work into this than Wes did in the original paper.");

        Comment tvComment3 = new Comment("@JediMediator", "It seems Huff's fondness for things being word-for-word identical goes back farther than previously thought.");

        thirdVideo.AddComment(tvComment1);

        thirdVideo.AddComment(tvComment2);

        thirdVideo.AddComment(tvComment3);

        List<Video> youTubeVideos = new List<Video>();

        youTubeVideos.Add(firstVideo);

        youTubeVideos.Add(secondVideo);

        youTubeVideos.Add(thirdVideo);

        foreach (Video video in youTubeVideos)

        {

            video.DisplayVideo();

        }

    }

}