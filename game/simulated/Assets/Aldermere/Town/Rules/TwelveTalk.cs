using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    // The twelve speak about what they are really doing with each other: the thing being bought, the promise that is late, the theft one of them suspects.
    public sealed partial class Speech
    {
        static string Thing(string item)=>item switch { "provision"=>"food","meal"=>"a meal","copper"=>"money",null=>"it",_=>item };
        /// What p says to q while they deal with each other, and what q answers. Ask with the next turn for more of the same talk.
        public static List<Line> Between(World w,Person p,Person q,int turn)
        {
            var list=new List<Line>(); var o=p.Doing; var mine=p.Toward(q); var theirs=q.Toward(p); int k=Mix(p.Id+q.Id,w.Now/60+turn*131); string item=Thing(o?.Item??o?.Promise?.Item); int price=o?.Item!=null && w.Price.TryGetValue(o.Item,out int x)?x*Math.Max(1,o.Qty):2; bool warm=mine.Warmth>=60,cold=theirs.Trust<30;
            void Say(params string[] scenes)=>Cast(list,Freshest(scenes,k&0xffff,x=>Opening(x,p.First,q.First,price,"Aldermere")),p.First,q.First,price,"Aldermere");
            string verb=turn==0?o?.Verb??"talk":"talk"; string due=o?.Promise!=null && o.Promise.Due<w.Now?"It should've been done by now.":"Is it going to be ready in time?";
            switch(verb)
            {
                case "buy": case "credit": Say(verb=="credit"?"A(I need "+item+", {b}, but I can't pay until later./B?How much later?/A+A few days. You know me./"+(cold?"B-I do. That's what worries me.":"B~I do. All right. A few days."):"A?Have you got "+item+", {b}?/B?How much do you need?/A."+(o.Qty>1?"Enough for "+o.Qty+".":"Just the one.")+"/"+(cold?"B~{p} copper. Coins first.":"B.{p} copper, for you./A=Done. You've saved my day."),"A.I'm after "+item+". What do you want for it?/B.{p} copper./A?Is that your best?/"+(warm?"B!For anyone else it'd be more.":"B~It's what it costs me, {a}.")); break;
                case "ask": Say("A-I hate to ask, {b}. Could you spare "+item+"?/B?Is it that bad?/A(I wouldn't be here otherwise./"+(theirs.Warmth>=50?"B+Let me see what I've got.":"B~I'm counting everything myself just now.")); break;
                case "barter": Say("A.I've no coins, but I've got "+Thing(o.Swap)+"./B?And what do you want for it?/A>Some "+item+". Fair's fair./B~Let me look at it first."); break;
                case "order": Say("A.{b}, I need something made. "+Tidy(Thing(o.Item))+", and it has to last./B?When do you need it?/A.Soon. I'll pay part of it now./"+(cold?"B~More than a part, if you don't mind.":"B+Then I'd better light the fire."),"A?Have you got time for an order?/B~That depends. What is it?/A>"+Tidy(Thing(o.Item))+". Nobody makes them like you do./B!Flattery costs extra."); break;
                case "mendorder": Say("A-It's cracked again. Can you save it?/B?Show me. What did you do, sit on it?/A~It did its job. That's what matters./B+Leave it here. I'll see what I can do."); break;
                case "hire": case "escorthire": case "haul": Say("A?There's something to be carried. Are you free?/B?How far, and how heavy?/A.Not far. Heavier than I'd like./B~Everything is. All right, what does it pay?"); break;
                case "deliver": case "handover": case "unload": Say("A>Here it is. "+Tidy(item)+", as I promised./B!You remembered!/A+I said I would./B=I won't forget that, {a}.","A.Careful, it's heavy./B?Is that all of it?/A+Every last one. Count, if you like./B!With you? No need."); break;
                case "repay": case "giveback": case "putback": Say("A.This is yours. I pay what I owe./B=I never doubted it./A!You did. A little./B!A little."); break;
                case "gift": case "offer": Say("A.Here, I've got more than I need. Take it./B?What do you want for it?/A!Nothing. Is that so strange?/B=Around here? A bit. Thank you, {a}."); break;
                case "borrow": Say("A?Could I borrow it? Only until I'm back./B~The last person who said that is still not back./A+You know where I live./B+That I do. Go on, then."); break;
                case "lesson": Say("A?Like this?/B>Slower. Let the hammer fall. You're not angry with it./A.And now?/B+Better. Again. A hundred times, and then we'll talk.","A-I've ruined it./B!Good. Now you know what too hot looks like./A?Did you ruin many?/B(More than I'll ever tell you."); break;
                case "tell": Say(Know(w,o.Fact,q)); break;
                case "askwitness": Say("A(Somebody took "+item+" from me. Did you see anything?/B?When was it?/A-It was there, and then it wasn't./B~I'll think. If I remember something, I'll come to you."); break;
                case "confront": Say("A*"+Tidy(item)+". You took it. Look at me./B?What? Who told you that?/A>Never mind who. Is it true?/B-... Can we not do this in front of everyone?"); break;
                case "report": Say("A.I've something to report. It's about a theft./B?Are you certain? It's a serious thing to say./A+Certain enough to stand here./B.Then tell me from the start."); break;
                case "forgive": Say("A.I know it was you. I'm not going to shout./B-... I'm sorry. I had no choice./A+Next time, knock. I'd have given it to you./B=I don't deserve that."); break;
                case "confess": case "apologise": Say("A-I have to tell you something, and you won't like it./B?What have you done?/A-I let you down. I knew it, and I did it anyway./"+(theirs.Warmth>=50?"B~... It took some nerve to come and say it. Sit down.":"B*Then don't expect me to smile about it.")); break;
                case "steal": break;
                case "sell": case "peddle": Say("A>Look at this. Fresh today. You won't get better./B?What do you want for it?/A.{p} copper, and it's yours./B~You'd sell sand to the river, {a}."); break;
                case "inquire": Say("A?Do you know where I can get "+item+"?/B~Not from me. I'm out./A-Everybody's out./B>Try the traders, when they come by."); break;
                case "getkey": Say("A?You've got the spare key, haven't you?/B?Who's asking?/A!Me. The one standing in front of a locked door./B+All right, all right. Bring it back."); break;
                case "postpone": Say("A-I won't be done in time, {b}. I'm sorry./B?How long do you need?/A.A day. Two at most./"+(cold?"B*You said that last time.":"B+Better late and good than early and broken.")); break;
                default: Chatter(w,p,q,Say,k,warm); break;
            }
            return Timed(list,40);
        }
        static string Know(World w,Fact f,Person q)
        {
            string who=f?.About==null?"somebody":f.About==q?"you":f.About.First; if(f==null) return "A(Between you and me .../B?What?";
            switch(f.Kind)
            {
                case "late": return "A>There's a crate that still hasn't been fetched. "+(f.Promise?.To==q?"It's for you!":"It's for "+f.Promise?.To?.First+".")+"/B?Since when?/A.Since this morning. It's just standing there./B+Then I'd better do something before supper's ruined.";
                case "theft": return "A(Watch your things around "+who+"./B?Why? What happened?/A("+(f.HeardFrom!=null?f.HeardFrom.First+" says":"I saw it myself:")+" "+Thing(f.Item)+" went missing, and it didn't walk./B-That's a hard thing to hear.";
                case "stock": return f.Value>0?"A.If you need "+Thing(f.Item)+", "+who+" has some./B?Are you sure?/A+I saw it. "+(f.Value>3?"Plenty.":"Not much, so hurry.")+"/B=You've saved me a walk.":"A.Don't bother asking "+who+" for "+Thing(f.Item)+". There's none left./B-Not again./A~That's what I said.";
                case "hungry": return "A-"+Tidy(who)+" isn't eating. I could see it./B?Did they say so?/A.You know how it is. They say they're fine./B+I'll take something round.";
                case "needs": return "A."+Tidy(who)+" is looking for "+Thing(f.Item)+"./B~Who isn't?/A>If you see any, say so./B+I will.";
                case "closed": return "A>The way's blocked over there. I had to turn back./B?Completely?/A+Not even a cat gets through./B=Good that you told me. I was just going that way.";
                case "word": return f.Value>=0?"A.You can count on "+who+". I've seen it./B?Really?/A+Kept a promise when it was hard. That says everything./B~Good to know.":"A("+Tidy(who)+" promised me something, and I'm still waiting./B~That's not the first time I've heard that./A-I wanted to believe it was./B+I'll be careful.";
                case "merchant": return "A!There's a merchant by the market!/B?With what?/A.A bit of everything. Go before it's gone./B+I'm already on my way.";
                default: return "A(I heard something about "+who+"./B?Good or bad?/A~That depends on who you ask./B!Then I'm asking you.";
            }
        }
        static void Chatter(World w,Person p,Person q,Action<string[]> say,int k,bool warm)
        {
            var news=p.Facts.Values.Where(f=>f.About!=q && f.Kind!="where" && f.Kind!="gear" && w.Now-f.SeenAt<2*World.Day && !(f.Kind=="theft" && f.About==p)).OrderByDescending(f=>f.SeenAt).ThenBy(f=>f.Key,StringComparer.Ordinal).Take(5).ToList(); var life=w.Lives.TryGetValue(p.Id,out var l)?l:null; var kid=life?.Children.FirstOrDefault(c=>c.Died==0);
            int pick=k%6; if(pick<2 && news.Count>0) { say(new[]{Know(w,news[k/7%news.Count],q)}); return; }
            if(pick==2 && kid!=null) { say(new[]{"B?How's "+First(kid.Name)+"?/A!"+(kid.Full<60?"Always hungry. Where does it all go?":kid.Distress>30?"Quiet lately. I don't like it when it's quiet.":"Growing out of every shirt I own.")+"/B+They do that. Then one day they carry you./A!I'll hold them to it.","A(I lie awake thinking about "+First(kid.Name)+". What sort of life it'll be./B+With you there? A good one./A-I hope so./B!And if not, there's always my cooking."}); return; }
            if(pick==3 && p.Dream!=null) { say(new[]{"B?What do you want, {a}? Really want?/A("+Tidy(p.Dream.Why.TrimEnd('.'))+"./B!And what's stopping you?/A~Coins. Hours. Me.","A(Don't laugh, but I've got a plan./B?I'm not laughing. What is it?/A>"+Tidy(p.Dream.Why.TrimEnd('.'))+"./B+Then do it. I'd like to see that."}); return; }
            if(p.Full<60) { say(new[]{"A-I haven't eaten since yesterday. Don't tell anyone./B*Why didn't you say so?/A~You've enough on your plate. Or not enough, I suppose./B+Come by tonight. That's not a question."}); return; }
            if(p.Rest<200) { say(new[]{"A-I'm so tired I greeted a post this morning./B?Did it answer?/A!It was politer than most people./B+Go to bed, {a}."}); return; }
            if(k/11%3>0) { say(small); return; }
            say(warm?new[]{"A!There you are. I've been wanting to tell you something all day./B?Well? Out with it./A~... I've forgotten what it was./B!Then it can't have been about me.","B?How are you, {a}? And don't say fine./A~... Fine-ish./B!That's the first honest answer today./A=It's good that you ask.","A?Do you think we'll still be standing here in twenty years?/B!You will. You never leave./A~Neither do you./B+No. Neither do I."}
                :new[]{"A.Quiet today./B~It was, until now./A!I'll take that as a welcome./B!Take it however you like.","A?Have you got a minute?/B~I've got exactly one./A.Then I'll just say good day./B+That's the best talk I've had all morning.","B?You're not from this street, are you?/A!I've lived here for years, {b}./B~I know. I'm just making conversation./A!You're terrible at it."});
        }
        /// A child of one of the twelve with a parent, or with another child.
        public static List<Line> WithChild(Person parent,Child c,int seed)
        {
            var list=new List<Line>(); int k=Mix(c.Id,seed); void Say(params string[] scenes)=>Cast(list,Freshest(scenes,k,x=>Opening(x,parent.First,First(c.Name),2,"Aldermere")),parent.First,First(c.Name),2,"Aldermere");
            if(c.Full<60) Say("B-I'm hungry./A+I know. Come, we'll find you something./B?Have you eaten?/A(Don't you worry about me."); else if(c.Distress>30) Say("B(Will you be here tonight?/A+I'll be here./B?Promise?/A+Promise. Hold my hand, it's crowded.");
            else if(c.Age<7) Say("B?What's that?/A.That's a chimney./B?What's it for?/A!So the house can breathe.","A?Where's your other shoe?/B~It went home./A!By itself?/B+It was tired.","B?Why do you have big hands?/A.To carry you when you're tired./B+I'm tired./A!Of course you are.","B(I've got a secret stone./A?May I see it?/B-No. It's asleep./A+Then we'll be very quiet.","B>That man's got no hair!/A(Not so loud, {b}./B?Did he lose it?/A!Yes, and he's stopped looking.","B>Look! A bird!/A!Where?/B-Gone. You're too slow./A+I'll be quicker next time.");
            else Say("A?Did you finish your work?/B+Nearly./A?What's nearly?/B~I know where it is.","B?When I'm grown, can I do what you do?/A!If you still want to by then./B?Don't you like it?/A+On most days. Today I do.","B?Did you get into trouble when you were small?/A(Once or twice./B!Somebody told me every day./A~Somebody has a very good memory.","A?What are you looking at?/B.That cloud. It's a boat./A+So it is. Where's it going?/B!Away from school.","B?Can we have a dog?/A?Who'd feed it?/B+Me!/A?And who'd feed it when you forget?/B~... You?","B?How many people live here?/A.More than you can count./B!I can count to a thousand./A+Then start. Tell me at supper.","A.Stand up straight. People can see you./B!They can see you too./A~... Fair. Let's both stand up straight./B!You first.");
            return Timed(list,26);
        }
    }
}
