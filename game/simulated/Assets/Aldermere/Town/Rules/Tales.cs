using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    // What people tell each other about their own day, and a memory of what was said near you, so that nobody around you repeats a line you have just heard.
    public sealed partial class Speech
    {
        /// What somebody did so far today, in their own order. Set by the game; without it people talk about other things.
        public static Func<Citizen,List<string>> Past;
        // Only the game fills this memory. In tests it stays empty and the same talk always has the same words.
        static readonly Dictionary<string,int> heard=new Dictionary<string,int>(); static int hearing;
        /// Tells the speakers that you have just read this line.
        public static void Remember(string text) { if(heard.Count>4000) heard.Clear(); heard[text]=++hearing; }
        public static void Forget() { heard.Clear(); hearing=0; }
        /// Starts at the line fate chose and takes the first one nobody has said lately, or the one that was said longest ago.
        static T Freshest<T>(IList<T> of,int start,Func<T,string> key)
        {
            if(heard.Count==0 || of.Count==1) return of[start%of.Count]; T best=of[start%of.Count]; int least=int.MaxValue;
            for(int i=0;i<of.Count;i++) { var x=of[(start+i)%of.Count]; if(!heard.TryGetValue(Tidy(key(x)),out int when)) return x; if(when<least) { least=when; best=x; } } return best;
        }
        // The first line of a scene as it will be read, which is how a scene is recognised.
        static string Opening(string scene,string an,string bn,int price,string place) { int cut=scene.IndexOf('/'); var s=(cut<0?scene:scene.Substring(0,cut)).Trim(); return s.Length<3?s:s.Substring(2).Trim().Replace("{a}",an).Replace("{b}",bn).Replace("{p}",price.ToString()).Replace("{place}",place); }
        void Scene(params string[] scenes) { string an=First(a.Name),bn=First(b.Name),pl=Place(a.Area); Cast(lines,Freshest(scenes,Roll(scenes.Length),x=>Opening(x,an,bn,Price,pl)),an,bn,Price,pl); }

        // Every pair is what somebody did, and the small things that happen while doing it.
        static readonly (string Key,string[] Tales)[] days=
        {
            ("water",new[]{"The rope slipped, and the bucket went down without me.","Five people in front of me at the well, and every one of them had a story.","I'd carried it all the way home before I saw the hole in the bucket.","The water was so cold it bit. I'm still shaking my fingers."}),
            ("washing",new[]{"I washed the same shirt twice. It's a good shirt, but it's not that good.","I found a coin in a pocket. Nobody at home will admit to it.","The soap's nearly gone, so we'll all be clean for two days and then not.","Half the street's stockings, and not one of them a pair."}),
            ("weav",new[]{"One wrong thread, and I only saw it an hour later. An hour!","The pattern came out right the first time. I just sat and looked at it.","The loom creaks so loudly now that I sing over it."}),
            ("spinning",new[]{"I had the thread as thin as a hair. Then the cat found it.","You go somewhere else in your head while you spin. I was at the sea.","Three spools before breakfast. My foot's still going."}),
            ("dye",new[]{"Look at my hands. That blue won't be gone before the week is.","It went in red and came out something I haven't got a word for.","The secret's to pull it out before you're sure. I'm never sure."}),
            ("sewing",new[]{"I sewed a sleeve on inside out. Beautiful stitching, though.","Somebody will be married in what I made this morning.","I've pricked every finger I've got, and I started with ten."}),
            ("forging",new[]{"The iron took the heat just right today. You could hear it.","A spark went down my boot. I danced, they clapped.","It cracked in the water. Two hours, gone with a hiss."}),
            ("mending",new[]{"You can tell how a person works from how their tool breaks.","It was held together with string. String! They'd worked all season with it.","I mended it so well that I nearly didn't give it back."}),
            ("nails",new[]{"Two hundred nails. I counted, because there was nothing else to think about.","Nobody ever thanks you for a nail. But try building without one."}),
            ("buying",new[]{"I went for bread and came home with onions. Don't ask me how.","They put the good ones on top again. I looked underneath this time.","I bargained for so long that we both forgot the price.","The last loaf, and the hand next to mine was quicker."}),
            ("school",new[]{"Somebody put a frog in the ink. It wasn't one of mine.","I explained it three times, three ways. Then a girl at the back explained it better.","We did the old kings again. They all seem to be called the same."}),
            ("lesson",new[]{"I got it wrong until it was suddenly right. I don't know what changed.","My master only nodded. You don't know what that nod's worth."}),
            ("pray",new[]{"It was so quiet in the temple that I heard my own stomach.","I lit a candle for my mother. It burned straight the whole time.","I went in with one worry and came out with half of it."}),
            ("patrol",new[]{"All quiet. One drunk, one lost child, one very proud goose.","My boots know the round by now. I just stand in them."}),
            ("watch",new[]{"Somebody shouted in the night. It was only a dream, somebody else's.","I watched the sun come up over the roofs. Nobody pays me for that part."}),
            ("gate",new[]{"One paper was upside down, and the fellow swore it was right.","A whole cart of cabbages, and I had to look under every one.","A man tried to pay the toll with a story. It was a good story, too."}),
            ("sweep",new[]{"I swept it out, the wind swept it in. We've come to an arrangement.","I found my own lost button in the gutter. After a month!"}),
            ("firewood",new[]{"Wet through, all of it. It'll smoke like a bad joke.","I carried it a mile and met three people who said I should've used a cart."}),
            ("load",new[]{"Four of us on one chest, and the smallest did all the work.","It said 'light' on the crate. Somebody has a sense of humour."}),
            ("deliver",new[]{"Third door on the left, they said. There's no third door on the left.","Nobody was home, so I left it with the neighbour. And then with hers."}),
            ("cook",new[]{"I turned round for one moment. One! And now it's soup.","I put in what we had. It turned out we had quite a lot of turnip.","They came to the kitchen before I called. That's when you know it's good."}),
            ("bath",new[]{"I fell asleep in the warm water. They had to knock.","You hear everything in the steam. People forget you're there."}),
            ("sawing",new[]{"The board split at the very last stroke. Of course it did.","I've sawdust in my ears. Say that again?"}),
            ("building",new[]{"We got the beam up on the first try, and nobody dared to breathe.","The wall's straight. It's the ground that's crooked, I told them."}),
            ("sowing",new[]{"The birds were behind me the whole row. I'm feeding them, really.","I found an old horseshoe in the furrow. It's over the door now."}),
            ("nurs",new[]{"One of them squeezed my hand today. Yesterday he couldn't.","They all say it doesn't hurt. Then you touch it."}),
            ("records",new[]{"Two people own the same hen, according to the book.","I found my grandfather's name on an old page. He owed a cheese."}),
            ("selling",new[]{"I sold the crooked one first. She said it had character.","They all want it cheaper, and then they buy two."}),
            ("play",new[]{"We were seven, and then four, and then somebody's mother came.","I won. I don't care what the others tell you."}),
            ("reading",new[]{"I read the same page four times. The street's too interesting.","The book ends badly. I'm not speaking to it."}),
            ("supper",new[]{"Somebody took the last piece while we were all being polite.","We laughed until it came out of my nose. Not a nice sight."}),
            ("visit",new[]{"I only went to say good day, and left with a jar of pickles.","They've moved all the furniture. I sat down where the chair used to be."}),
            ("work",new[]{"It was one of those days when your hands know it and your head can stay out.","I was nearly done, and then they asked for one small change."}),
        };
        // Something you really did today, told as a story, and the other one has one too.
        bool Morning(bool good)
        {
            if(Past==null || a.Age<14 || b.Age<14) return false; var mine=Tale(a,0); if(mine.Tale==null) return false;
            A(Tone.Plain,"You should have seen me today, "+mine.Doing+".","I spent half the day "+mine.Doing+".","So there I was, "+mine.Doing+".","Do you know what happened? I was "+mine.Doing+" ...","I've been "+mine.Doing+". Never again. Well, until tomorrow.","Ask me how it went, "+mine.Doing+"."); A(good?Tone.Laugh:Tone.Shrug,mine.Tale);
            B(good?Tone.Laugh:Tone.Ask,"No! And then?","That could only happen to you.","I wish I'd been there.","And you just stood there?","You tell it as if it were a battle.","That's nothing, wait until you hear mine.","Don't make me laugh, I've got a stitch.","Oh dear. Was anybody watching?","That sounds like my whole week.","Serves you right for getting up.");
            var theirs=Tale(b,1); if(theirs.Tale!=null && theirs.Tale!=mine.Tale) { B(Tone.Plain,"I was "+theirs.Doing+".","With me it was "+theirs.Doing+".","I had my share too, "+theirs.Doing+"."); B(good?Tone.Laugh:Tone.Sad,theirs.Tale); A(Tone.Agree,"We're a fine pair.","And tomorrow we do it all again.","Then we've both earned our supper.","I feel better already.","One day we'll laugh about it. Today, even.","You always win at this."); }
            else A(Tone.Shrug,"And tomorrow I'll do it all again.","Well. That was my day. It's a small one, but it's mine.","That's all of it. I told you it wasn't much.","I'm only telling you because you asked. You did ask, didn't you?"); return true;
        }
        (string Doing,string Tale) Tale(Citizen c,int salt)
        {
            var past=Past(c); if(past==null) return (null,null); var fit=new List<(string,string[])>(); foreach(var d in past) { int cut=d.IndexOf(' '); string verb=cut<0?d:d.Substring(0,cut); if(!verb.EndsWith("ing",StringComparison.Ordinal) || d.StartsWith("talking",StringComparison.Ordinal) || d.StartsWith("walking",StringComparison.Ordinal) || d.IndexOf("House ",StringComparison.Ordinal)>0) continue; foreach(var x in days) if(d.IndexOf(x.Key,StringComparison.Ordinal)>=0) { fit.Add((d,x.Tales)); break; } }
            if(fit.Count==0) return (null,null); var one=fit[Roll(fit.Count)]; return (one.Item1,Freshest(one.Item2,Roll(one.Item2.Length),x=>x));
        }
        // Small talk that goes somewhere. None of it claims anything about the estate that is not so.
        static readonly string[] small=
        {
            "A?If you could live anywhere, where would it be?/B~Here. But with a bigger window./A!That's all?/B+And a quieter neighbour. No offence.",
            "A(I had the strangest dream. I could read every sign in town, and they all said my name./B?Was it a good dream?/A~I still don't know. I woke up looking for a sign./B!There's one behind you. It says 'Bread'.",
            "A?What was the best meal you ever had?/B.Pears. Stolen ones, when I was nine./A!Why stolen?/B(They taste better when you've run.",
            "A?Who taught you to whistle like that?/B-My father. It's about all he left me./A+Then he left you something nobody can tax./B!Don't say that loudly.",
            "A.I counted them on the way here. Forty-one chimneys./B?Why would you count chimneys?/A~I'd run out of windows./B!You need a holiday, {a}.",
            "A?Do you ever talk to yourself?/B+All the time. It's the only way to get a sensible answer./A!And do you win the arguments?/B-Hardly ever.",
            "A.My grandmother said you can tell a town by its bread./B?And what does ours tell her?/A!That we're a bit crusty, and soft in the middle./B+She'd have liked it here.",
            "A?What would you do with a whole day off?/B.Sleep until the bells give up./A?And then?/B!Lie there and be proud of it.",
            "A(I've started to learn a song. Don't tell anyone./B?Sing it, then./A-I only know the first line./B!Then sing it several times.",
            "A?Have you ever seen the sea?/B-No. Have you?/A.Once, from a hill. It didn't stop./B~One day I'll go. I say that every year.",
            "A.Somebody left flowers on our step./B!Oh? Who?/A~No note. My whole house is in uproar./B(It wasn't me. But I like whoever it was.",
            "A?Do you believe in luck?/B~On good days./A!And on bad ones?/B*On bad ones I believe in other people's.",
            "A.I tried to teach the dog to fetch the paper from the clerk./B?And?/A-It fetched the clerk's shoe./B!Then you've got a shoe. That's a start.",
            "A?Which would you rather be, rich or well remembered?/B.Rested./A!That wasn't one of the choices./B+It never is.",
            "A.My knees said it would rain, and my neighbour's knees say it won't./B!Whose are older?/A+Hers, by ten years./B~Then I'd leave the cloak at home.",
            "A(I put salt in the honey jar this morning./B-No./A+And I ate it, so that nobody would know./B!You're the bravest fool I've ever met.",
            "A?What's the first thing you remember?/B.A blue door. I've never found it again./A~Maybe they painted it./B+I look at every door just the same.",
            "A.I met a man who claimed he'd walked round the whole estate./B?How long did it take?/A~He wouldn't say. He kept asking for new boots./B!Then it's true.",
            "A?If you met yourself in the street, would you say hello?/B~I'd pretend I hadn't seen me./A!So would I. With you, I mean./B*Thank you very much.",
            "A.They say every street here has one house that nobody remembers building./B?And which one's ours?/A(I thought it was yours./B!That explains the staircase.",
            "A?Can you keep a secret?/B+Better than you can./A~Then I'd better not tell you. You'd make me feel bad about it./B*You can't stop there!",
            "A.I gave my old coat away yesterday. Then I froze all evening./B?Do you want it back?/A!No. I saw it go by, and it looked happier./B+You'll go straight to heaven, and in shirtsleeves.",
            "A?What's that tune you're always humming?/B~Am I humming?/A!For years, {b}. The whole street knows it./B-And nobody ever said?",
            "A.When I'm old, I'll sit on that bench and shout at everyone who runs./B!You do that now./A+I'm practising./B~Keep a place for me.",
        };
        bool Small() { if(a.Age<14 || b.Age<14) return false; Scene(small); return true; }
    }
}
