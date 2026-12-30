using System;
using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class Child
    {
        public bool Noble, CrownWard;
        public int Invitations, Tutorials, LastScore, LastRank, TutorialUntil;
    }

    public sealed partial class World
    {
        public bool NoblePressure, RoyalOrder;
        public int Displacements;

        // Fictional test conditions only. No titles are inferred from names or wealth.
        public void CourtScenario()
        {
            NoblePressure=RoyalOrder=true;

            var ward=Children.Single(c=>c.Id=="C01-0001-3");
            ward.Preference="Mere";
            ward.Noble=true;
            ward.CrownWard=true;
            FundTestCohort();
        }

        public void FundTestCohort()
        {
            foreach(var c in Children.Where(x=>x.Age>=10 && x.Age<=17 && (x.Home=="C01-0001" || x.Home=="C01-0007")))
            {
                var p=c.Parents.First();
                Open(p.Id,Copper,Count(p.Id,Copper)+(c.Noble?NobleTuition:Tuition));
            }
        }

        static int Skill(Child c) => c.Campus=="Mere"?c.Magic:c.Sword;
        static int Exam(Child c) => Skill(c)*3+c.Intelligence;

        void TutorialsAtFour()
        {
            int day=Now/Day%Cycle;
            if(day>=TermDays) return;
            foreach(var college in Colleges)
            {
                var eligible=Children.Where(c=>c.Campus==college && c.Health>0 && c.Full>=20)
                    .OrderByDescending(Exam).ThenBy(c=>c.Invitations)
                    .ThenBy(c=>c.Id,StringComparer.Ordinal).ToList();
                if(eligible.Count==0) continue;
                var leader=eligible.First();
                // Two royal sessions, two house sessions and two protected open sessions.
                var pupil=(day%3==0 && RoyalOrder ? eligible.FirstOrDefault(c=>c.CrownWard) :
                    day%3==1 && NoblePressure ? eligible.FirstOrDefault(c=>c.Noble) : null) ?? leader;
                if(pupil!=leader)
                {
                    Displacements++;
                    Note(college+" gave "+pupil.Name+" the tutorial ahead of "+leader.Name);
                }
                pupil.Invitations++;
                pupil.TutorialUntil=Now+60;
                Learn(pupil,true);
                if(pupil.Activity=="Skipping study")
                    Note(pupil.Name+" wasted the reserved tutorial at "+college);
            }
        }

        void GradeTerm()
        {
            foreach(var college in Colleges)
            {
                var pupils=Children.Where(c=>c.Campus==college).ToList();
                foreach(var c in pupils)
                {
                    c.LastScore=Exam(c);
                    c.LastRank=1+pupils.Count(other=>Exam(other)>c.LastScore);
                    Note(college+" practical exam. "+c.Name+" placed "+c.LastRank+" with "+c.LastScore);
                }
            }
        }
    }
}
