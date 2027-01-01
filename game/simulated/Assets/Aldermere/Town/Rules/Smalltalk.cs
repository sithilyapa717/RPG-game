using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    // The talk that fills most of a day: supper, chores, weather, prices, work and other people's children.
    public sealed partial class Speech
    {
        // One whole exchange, written as "A mood words / B mood words". The marks are a letter for who speaks and a letter for how.
        void Act(params string[] scenes)
        {
            Scene(scenes);
        }
        string Child(string home) { var k=r.Homes[home].Where(x=>x.Death==0 && x.Age<16).OrderBy(x=>Mix(x.Id,seed)).FirstOrDefault(); return k==null?null:First(k.Name); }

        void Supper()
        {
            var home=r.Homes[a.Home].Where(x=>x.Death==0).ToList(); int food=home.Sum(x=>x.Food); string kid=Child(a.Home);
            if(food<2) Act("A.This is the last of it. Eat slowly./B-You have mine. I ate at work./A!Liar. Eat./B+Half each, then.","A-I made it stretch. It's mostly water, I'm sorry./B+It's warm. Warm is good./A?What do we do tomorrow?/B.Tomorrow I go out before the sun and I come back with something.","B?Is there any more?/A-Not tonight./B~I wasn't that hungry anyway./A(I know. Thank you for saying it.");
            else if(kid!=null && kid!=First(a.Name) && kid!=First(b.Name) && Roll(3)==0) Act("A.Leave some for "+kid+"./B!"+kid+" has had two already./A!Growing. You did the same at that age, your mother says./B~My mother says a lot of things.","A?Has "+kid+" eaten?/B~Pushed it around the plate and called it a castle./A!Did you at least admire the castle?/B!It had a gate and everything.","A(Did you hear what "+kid+" said to the neighbour?/B?Oh no. What?/A!\"Your nose is bigger than your house.\"/B!... Well, that isn't wrong.");
            else Act("A.Sit, before it gets cold./B!Smells better than anything at the inn./A?So? What happened out there today?/B.I talked to half the street. Nobody knows anything, and everybody has an opinion.","A.There's enough for seconds tonight./B!Say that again. Slowly./A!Seconds. Tonight. For you./B=I knew there was a reason I came home.","B?What is it?/A>Turnip./B?And yesterday?/A>Also turnip. But today there's an onion in it.","A?You're quiet tonight./B.Just tired. "+Moan(b.Job)+"/A+Then eat, and don't talk. I'll talk for both of us./B!You always do.","A?Do you remember that stew my mother used to make?/B!I remember chewing it./A*It was good!/B+It was good exercise. No, no, it was good.","A.Knife. Bread. And tell me something nice./B>The sun came through the smoke tonight, all gold. I stood there like a fool./A!Then you were late because of the sun./B+That's my story, and I'm keeping it.","B!I could eat the table./A>Start with the plate./B?Did you salt this?/A*Do you want to cook tomorrow?","A?Who left the door open? It's freezing in here./B~The door leaves itself open./A!Then tell the door it's washing up tonight./B+I'll let it know.");
        }
        void Indoors()
        {
            Act("A?Did you fetch the water, or am I dreaming?/B+Done, and the wood too. You may thank me now./A!Who are you, and what have you done with {b}?/B!Peace! I'm going, I'm going.","A?Whose turn is it to sweep? And don't say mine./B~I was going to. Then I sat down./A*You always were going to./B!I'll make it up to you at supper.","A?Have you seen my other boot?/B>Where you kicked it off. As always./A!You could just say 'by the door'./B!And miss your face?","A.The roof's dripping again. Right on my side./B~Then sleep on my side./A?And where do you sleep?/B-... Under the drip, I suppose.","A(Listen. Next door are at it again./B?What about this time?/A(Something about a goat./B!It's always about the goat.","A.I mended your shirt. Third time this month./B=You didn't have to./A!I did. I could see your elbow from the street./B!It's a very good elbow.","A?Are we all right? For money, I mean./B.We've "+(a.Coins+b.Coins)+" copper between us. We've had less./A~We've had more, too./B+And we were just as tired. Come on. It'll do.","B?What are you smiling about?/A!Nothing. It's warm, and nobody's shouting./B(Don't say it out loud. They'll hear you./A!Shh, then.","A.I had the strangest dream. We lived on a boat./B?Did it leak?/A!Of course it leaked. You built it./B*I'd like to see you build a boat.","A?Will you be late tomorrow?/B~Depends who's shouting./A.I'll leave the lamp on./B=You always do. That's how I find the house.");
        }
        void Weather()
        {
            if(Harvest) Act("A.Smell that? They're cutting the fields./B-My back can feel it from here./A!You haven't cut a stalk in years./B+My back remembers.","A?Are you going out for the harvest?/B~Everyone with two arms is./A+Then I'll see you out there. Bring water./B!Bring songs. It goes quicker.","A>Look at those carts. Full to the top!/B+That's winter, that is. That's us not starving./A!You say the nicest things./B~I'm a practical person.");
            else if(Season<20) Act("A.They've started ploughing. Won't be long till it's all green./B+My favourite time of year. Ask me again in a month./A!You say that every season./B!And I mean it every season.","A?Have you seen the birds behind the plough?/B!They eat better than we do./A~They get up earlier./B+Fair enough.","A.There's still ice in my bucket of a morning./B-I put my socks on in bed./A!I never took mine off./B!Don't tell me that.");
            else if(Season<270) Act("A.Everything's growing. Even the weeds on my step./B>Call it a garden. Nobody will know./A!I'll charge people to look at it./B!I'd pay. Once.","A.It stays light so long now. I don't know when to stop working./B+When your knees say so./A-They've been saying so since noon./B!Then listen to them, for once.","A?Do you think it'll rain?/B>Ask a farmer. Whatever you want, they'll say the opposite./A!I am asking somebody who doesn't know. It's kinder./B~Then no. Yes. Maybe.","A.I slept with the window open last night./B?And the noise?/A!Frogs, two drunks and a love song./B!Which of the two drunks was singing?");
            else Act("A-The cold gets into my knees earlier every year./B?Have you got enough wood in?/A+Enough, if nobody visits. So come and visit./B!I'll bring my own log.","A.You can tell it's winter. Even the gossip's slower./B!Mine isn't. Come here, I'll tell you something./A?About whom?/B(Not here. Somewhere warm.","A?How many layers is that?/B!All of them./A!You look like a haystack./B~A warm haystack.");
        }
        void Prices()
        {
            if(r.PriceIndex>=3) Act("A*{p} copper for one meal! Did you see that?/B-I've started skipping breakfast so the little ones don't./A?How do you manage? Really?/B>Soup. Everything becomes soup.","A-I took the same purse as last week and came home with half./B-The stores are low. It'll get worse before it gets better./A?Who told you that?/B~My own cupboard.","A*Somebody's getting rich on this, and it isn't me./B+It isn't the farmer either. I asked./A?Then who?/B~Nobody. There just isn't enough. That's the worst of it.");
            else Act("A!Only {p} copper for a meal now. I bought two and felt rich./B+Put some by. Good years make people careless./A~The farmers grumble, though./B!If a farmer ever stops grumbling, I'll start worrying.","A?Where do you buy yours? Mine was mostly crust./B>The one at the end. Smile, and you get the soft ones./A!I did smile./B!Then smile less.","A.Bread's the same price, but I swear it's shrinking./B!Or you're growing./A*Careful./B!I'm only saying there are two ways to look at it.","A?Do you haggle?/B~I try. Then they tell me about their children, and I pay double./A!They don't have children. I checked./B*What?!");
        }
        void Labour()
        {
            if(b.Age<18 || a.Age<18) { bool lead=a.Age<18; if(lead) { B(Tone.Ask,"And what do they have you doing all day?"); A(Tone.Shrug,"Fetching. Carrying. Being in the way."); B(Tone.Laugh,"That's how all of us started."); A(Tone.Ask,"When does it stop?"); B(Tone.Laugh,"I'll tell you when it does."); } else { A(Tone.Plain,Moan(a.Job)); B(Tone.Ask,"Why do you do it, then?"); A(Tone.Plain,Pride(a.Job)); B(Tone.Agree,"I hope I find something like that."); } return; }
            switch(Roll(4))
            {
                case 0: A(Tone.Plain,Moan(a.Job)); B(Tone.Shrug,b.Job=="retired"?"I did my years of that. I don't miss it. Well. A little.":"You think that's bad? "+Moan(b.Job)); A(Tone.Laugh,"Shall we swap? One week.","All right, you win."); B(Tone.Refuse,"No thank you. I'll keep my own misery.","You'd last an hour. So would I."); break;
                case 1: A(Tone.Ask,"How's work?"); B(Tone.Shrug,Moan(b.Job)); A(Tone.Agree,"But you'd miss it."); B(Tone.Laugh,"Don't tell anyone. "+Pride(b.Job)); break;
                case 2: B(Tone.Ask,"Still "+(a.Job=="retired"?"taking it easy":"at the "+Trade(a.Job))+"?"); A(Tone.Plain,a.Mastery>60?"Longer than I care to count. And I'm still learning.":"Every day. I'm getting better at it, slowly."); B(Tone.Ask,"What's the best part?"); A(Tone.Laugh,Pride(a.Job)); break;
                default: A(Tone.Sad,"I'm worn out. "+Moan(a.Job)); B(Tone.Ask,"When did you last take a day for yourself?"); A(Tone.Laugh,"What's that? Is it something you eat?"); B(Tone.Point,"Rest day. The green. Bring nothing but yourself."); break;
            }
        }
        /// Somebody grown up and somebody else's child.
        void Kid(bool good)
        {
            bool lead=a.Age<14; Citizen child=lead?a:b,big=lead?b:a; string kid=First(child.Name),up=First(big.Name),home=First(Parent(child)?.Name); void C(Tone t,params string[] s) { if(lead) A(t,s); else B(t,s); } void G(Tone t,params string[] s) { if(lead) B(t,s); else A(t,s); }
            if(child.Hunger>0) { C(Tone.Sad,"I'm hungry."); G(good?Tone.Ask:Tone.Shrug,good?"When did you last eat, "+kid+"?":"So is everybody."); if(good) { C(Tone.Shrug,"Yesterday. I think."); G(Tone.Point,"Tell them at home I said to go to the alms table. No shame in it."); } return; }
            switch(Roll(7))
            {
                case 0: G(Tone.Ask,"Does "+(home=="somebody"?"anybody":home)+" know you're out here?"); C(Tone.Shrug,"Maybe."); G(Tone.Laugh,"That's a no, then."); C(Tone.Whisper,"You didn't see me."); G(Tone.Agree,"Who said that? I see nobody."); break;
                case 1: C(Tone.Ask,"What are you doing?"); G(Tone.Plain,big.Job=="retired"?"Sitting. It takes years of practice.":"Working. "+Moan(big.Job)); C(Tone.Ask,"Why?"); G(Tone.Laugh,"Do you know, nobody's ever asked me that."); break;
                case 2: G(big.Temper>60?Tone.Angry:Tone.Point,big.Temper>60?"Not by my door! Play somewhere else!":"Mind the carts when you run, "+kid+"."); C(Tone.Shrug,big.Temper>60?"We weren't even loud!":"I'm faster than a cart."); G(big.Temper>60?Tone.Refuse:Tone.Laugh,big.Temper>60?"I could hear you through the wall.":"That's what the last one said."); break;
                case 3: G(Tone.Laugh,"Look at you, "+kid+"! You were this high a week ago."); C(Tone.Refuse,"I was never that small."); G(Tone.Agree,"You were. You cried when I sneezed."); C(Tone.Laugh,"Do it again! Sneeze!"); break;
                case 4: C(Tone.Ask,"Is it true there are monsters outside?"); G(Tone.Plain,r.Councils[a.Area].Danger>45?"Some. That's why you stay inside the last houses.":"Not many. And they're more afraid of the watch than you are of them."); C(Tone.Point,"I'm not afraid."); G(Tone.Agree,"Then you can tell me when it's safe to come out."); break;
                case 5: C(Tone.Point,"I can count to a hundred!"); G(Tone.Ask,"Can you? Go on, then."); C(Tone.Plain,"One, two, three, ... a hundred."); G(Tone.Laugh,"Faster than anybody I know."); break;
                default: G(Tone.Ask,"What do you want to be, "+kid+"?"); C(Tone.Plain,child.Trade!=null?"I like "+Trade(child.Trade)+".":"Tall."); G(Tone.Laugh,child.Trade!=null?"Then somebody had better teach you.":"That comes by itself. What else?"); C(Tone.Shrug,"And rich.","And left alone."); break;
            }
        }
        /// What somebody answers when the traveller speaks to them. Ask again and they tell you something else.
        public static string ToTraveller(Region r,Citizen c,string doing,int turn,bool fed)
        {
            var s=new Speech(r,c,c,Mix(c.Id,turn*7919+r.Days)); var say=new List<string>(); string home=r.Homes[c.Home].FirstOrDefault(x=>x!=c && x.Death==0) is Citizen h?First(h.Name):null; var kids=r.Homes[c.Home].Where(x=>x!=c && x.Death==0 && x.Age<16).ToList(); var lost=s.Lost(c); string d=doing??""; if(d.StartsWith("on the way: ",StringComparison.Ordinal)) d=d.Substring(12);
            if(c.Hunger>0) say.Add(c.Age<14?"Have you got any food? Please?":"We've nothing left at home, and I have "+c.Coins+" copper. If you can spare a meal, I won't be too proud.");
            if(c.GriefUntil>r.Days) say.Add(lost!=null?"Forgive me, I'm poor company. We lost "+First(lost.Name)+". "+s.Memory(lost):"Forgive me. There's been a death, and I'm not myself.");
            if(c.FeverUntil>r.Days) say.Add("Keep back a little. It's the fever. Give me a few days."); if(fed) say.Add("You fed me when you didn't have to. I tell everyone about it.");
            if(c.Age<14) { say.Add(s.One("Is that sword real? Can I hold it? Just for a bit?","I'm not supposed to talk to strangers. What's your name?","Have you ever seen a monster? How big? Bigger than that house?")); if(home!=null) say.Add("I live with "+home+". It's that way. You can't come in, it's messy."); }
            else
            {
                if(c.Betrothed!=null) say.Add("I'm getting married, to "+s.Name(c.Betrothed)+"! In "+N(Math.Max(1,c.Wedding-r.Days),"day")+". I tell everyone. I can't help it."); if(c.Due>0) say.Add("There's a little one on the way. We've painted the cradle twice."); if(c.Debt>0) say.Add("I'm working off "+c.Debt+" copper. It's a long road, but I'm on it.");
                if(c.WorkSite!=null) say.Add("We're putting a house up. Come back in a while and there'll be people living where there's only air now."); if(c.Learning!=null) say.Add("I'm learning "+Trade(c.Learning)+". "+(c.Master!=null?s.Name(c.Master)+" is teaching me. ":"")+"Ask me again when I'm good at it."); if(c.Carries!=null) say.Add("I'm trying to carry on what "+s.Name(c.Carries)+" left behind. Big shoes."); if(c.Rival!=null && c.Grudge>25) say.Add("If you meet "+s.Name(c.Rival)+", don't believe everything you hear about me.");
                if(c.Moved>0 && r.Days-c.Moved<60) say.Add("I'm new here myself. I still get lost behind the well."); if(r.Floods.ContainsKey(c.Area)) say.Add("You've seen the fields? That's the river's doing. We'll need every hand."); if(r.PriceIndex>=3) say.Add(r.LocalPrice(c.Area)+" copper for a meal. Remember when that was a day's wages? It still is."); if(r.Councils[c.Area].Danger>50) say.Add("Stay inside the last houses after dark. I mean it.");
                if(kids.Count>0) say.Add(kids.Count==1?s.One(First(kids[0].Name)+" is why I get up in the morning. Often before I want to.","I've got "+First(kids[0].Name)+" at home. "+kids[0].Age+" years old, and already knows better than me.","If you see "+First(kids[0].Name)+", say it's time to come home. It won't help, but say it.","I promised "+First(kids[0].Name)+" I'd be home before dark. I say that every day."):s.One(kids.Count+" children, "+First(kids[0].Name)+" the loudest. I come to work to rest.","If you find a small shoe, it's ours. I've "+kids.Count+" at home, and never enough shoes.",First(kids[0].Name)+" and "+First(kids[1].Name)+" fought over a stick this morning. A stick!","Ask me what I want most. One quiet hour, and all "+kids.Count+" of them asleep.",First(kids[0].Name)+" asked me where the sun sleeps. I've been thinking about it all day.")); if(c.Friend!=null) say.Add(s.One("Do you know "+s.Name(c.Friend)+"? Best friend I have. Say hello from me.","I'm meeting "+s.Name(c.Friend)+" later. We'll put the whole place to rights.","If it weren't for "+s.Name(c.Friend)+", I'd have left years ago.")); say.Add(s.Moan(c.Job)); say.Add(s.Pride(c.Job)); if(c.Age>=65) say.Add(s.One("I've seen "+c.Age+" winters. The trick is to keep breathing.","Sit a while. Nobody listens to old people, and we know everything."));
            }
            int heavy=c.Hunger>0 || c.GriefUntil>r.Days || c.FeverUntil>r.Days || c.Betrothed!=null || c.Due>0?0:Mix(c.Id,3)%say.Count; string pick=say[(heavy+turn)%say.Count]; string start=turn==0?s.One("Good day. ","Oh, hello. ","Yes? "):""; string now=turn==0 && d.Length>0 && c.Hunger==0 && c.GriefUntil<=r.Days?"I'm "+d+". ":""; return start+now+pick;
        }
        /// A few words in passing, for people who know each other.
        public static string Passing(Region r,Citizen a,Citizen b,int minute,int seed)
        {
            string n=First(b.Name),hour=minute<300?"Morning":minute<660?"Afternoon":"Evening"; int k=Mix(a.Id+b.Id,seed); string One(params string[] of)=>of[k%of.Length];
            if(a.Rival==b.Id) return One("Hmph.","Watch where you're walking.","You again."); if(b.GriefUntil>r.Days) return One("I'm so sorry, "+n+".","If you need anything, "+n+" ..."); if(a.Age<14) return One("Hello, "+n+"!","Hey, "+n+"!","Can't stop! Playing!"); if(a.GriefUntil>r.Days) return One("... "+n+".","Not today, "+n+".");
            if(b.Due>0 && k%3==0) return "Not long now, "+n+"!"; if(b.Betrothed!=null && k%3==0) return "There goes the happy one!"; if(Region.Close(a,b)) return One(n+"! Supper later?","Don't forget what I told you!","Looking good, "+n+"!","Home before dark, yes?","There's my favourite face."); if(a.Temper>70) return One(n+".","Can't stop.","Mind your feet.");
            return One(hour+", "+n+".","Hello, "+n+"!",n+"! Keeping well?","Busy, busy!","Mind the step there.",hour+"! Give them my best at home.");
        }
    }
}
