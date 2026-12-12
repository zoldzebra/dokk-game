namespace Game.Models;

public class Evaluation
{
    public static string GetTotalEvaluation(int total)
    {
        return total switch
        {
            < 100 => "A pontjaid alapján érdemesebb elmélyültebben átgondolni az oktatási innováció gyakorlatát. Legközelebb építs a játék tanulságaira, legjobb, ha még egyszer játszol!",
            < 120 => "Eleget tanultál ahhoz az oktatási innovációról, hogy a későbbiekben ne legyél elveszve egy ilyen felsőoktatási helyzetben!",
            < 140 => "Jó ismerője lettél az oktatási innovációnak, jó teljesítményt nyújtottál!",
            < 150 => "Szakértője lettél az oktatási innovációnak, kimagasló teljesítmény!",
            _ => "Mestere lettél az oktatási innovációnak, csúcsteljesítmény!"
        };
    }

    public static string GetMotivationEvaluation(int success)
    {
        return success switch
        {
            < 17 => "A <hedgie-b>hallgatók motivációja</hedgie-b> alig erősödött. Ahhoz, hogy az oktatási innovációnak értelme legyen, ennél nagyobb hatással kell bírnia a hallgatókra.",
            < 28 => "A <hedgie-b>hallgatók motivációja</hedgie-b> erősödött az újításaitok hatására, de azért érdemes átgondolnod, hogyan lehetett volna az újításaitokat úgy végig venni, hogy az jobban tetszen a hallgatóknak, ők maguk jobban bevonódjanak és a magukénak érezzék a változásokat.",
            < 33 => "A <hedgie-b>hallgatók motivációja</hedgie-b> pozitívan fejlődött. A véghez vitt újításaitoknak volt értelme.",
            < 37 => "A <hedgie-b>hallgatók motivációja</hedgie-b> kimagasló mértékben javult. A véghez vitt újításaitok teljes mértékben meghozták a kívánt hatást.",
            _ => "A <hedgie-b>hallgatók motivációs</hedgie-b> szintje elképesztő mértékben emelkedett. A véghez vitt újításaitok nemcsak meghozták a kívánt hatást, hanem messze túlszárnyalták azt!"
        };
    }

    public static string GetEnergyEvaluation(int currentEnergy, int initialEnergy)
    {
        var energyLoss = initialEnergy - currentEnergy;
        return energyLoss switch
        {
            >= 35 => "Mindezt viszont úgy érted el, hogy sok <hedgie-b>energiát</hedgie-b> áldoztál az újításra. Erre figyelj máskor, nehogy hosszú távon túlzottan kimerülj oktatóként!",
            _ => "Ráadásul mindezt úgy érted el, hogy jól gazdálkodtál az <hedgie-b>energiáddal</hedgie-b>."
        };
    }

    public static string GetHalftimeEvaluation(StatType statType, int currentValue, int initialValue, ILogger logger)
    {
        var statGain = currentValue - initialValue;
        var level = statGain switch
        {
            < 3 => EvaluationLevel.Bad,
            < 5 => EvaluationLevel.Average,
            _ => EvaluationLevel.Good
        };

        var text = GetHalftimeText(statType, level);
        if (text == string.Empty)
            logger.LogWarning("No halftime assessment text for stat {StatType} and level {Level}", statType, level);
        return text;
    }

    public static string GetTerminalEvaluation(StatType statType, int currentValue, int initialValue, ILogger logger)
    {
        var statGain = currentValue - initialValue;
        var level = statGain switch
        {
            < 9 => EvaluationLevel.Bad,
            < 13 => EvaluationLevel.Average,
            _ => EvaluationLevel.Good
        };

        var text = GetTerminalText(statType, level);
        if (text == string.Empty)
            logger.LogWarning("No terminal assessment text for stat {StatType} and level {Level}", statType, level);
        return text;
    }

    private static string GetTerminalText(StatType statType, EvaluationLevel level)
    {
        return statType switch
        {
            StatType.SelfReflection => level switch
            {
                EvaluationLevel.Good => "Nagyon sok pontot szereztél, látszik, hogy rendszeresen gondolkozol a tanítás megújításáról és ennek kapcsán saját oktatói tanulásodról. Nem a kihívásoktól mentes fejlődés a fontos, hanem az újítások eredményeinek elemzése, értékelése. Ebben jó példa lehetsz mások számára is, segíts nekik bátran!",
                EvaluationLevel.Average => "Elég sok pontot szereztél, látszódik a fejlődés az önreflexió terén. Érdemes talán gyakrabban és mélyebben elemezni azokat a helyzeteket, amelyek segíthetnek az oktatás megújításának értékelésében és a saját oktatói tanulásod elemzésében.",
                EvaluationLevel.Bad => "Kevés pontot sikerült gyűjtened az önreflexió terén. Úgy tűnik, inkább a rutinjaidra hagyatkozol az oktatásban, pedig érdemes lenne rendszeresebben és elmélyültebben elemezni a fejlesztések eredményeit, és azt, hogy oktatóként miben és hogyan érdemes még fejlődni.",
                _ => string.Empty
            },
            StatType.Competency => level switch
            {
                EvaluationLevel.Good => "Nagyon sok pontot szereztél, látszik, hogy szívesen tanulsz új dolgokat az oktatás kapcsán, jól használod a pedagógiai tudásod a hallgatói tanulás eredményesebbé tétele és az innovatív megoldások megtalálása érdekében. Biztatunk arra, hogy kollégáiddal is bátran oszd meg jógyakorlataid, pedagógiai ötleteid akár konferenciákon, publikációk formájában is!",
                EvaluationLevel.Average => "Elég sok pontot szereztél, látszik, hogy gazdagodott a felsőoktatás-pedagógiai tudásod, és látod, hogy ez hogyan segíti az oktatás megújítását, valamint a hallgatók tanulásának sikerességét. A továbbiakban is keresd a tanulási lehetőségeket, akár formálisabb képzések, konferenciák, akár informális kollegiális beszélgetések keretében.",
                EvaluationLevel.Bad => "Kevés pontot sikerült gyűjtened, talán kevésbé tartod fontosnak a pedagógiai kérdésekben való elmélyülést. Fontos lehet jobban tájékozódni ezen a területen, mert a felsőoktatás és a világ gyors változásainak értelmezéséhez, átgondolt újítások, oktatási megoldások megtalálásához ma már nélkülözhetetlen a pedagógiai felkészültség.",
                _ => string.Empty
            },
            StatType.Initiative => level switch
            {
                EvaluationLevel.Good => "Nagyon sok pontot szereztél, látszik, hogy felismered a változtatásra alkalmas helyzeteket, képes vagy katalizálni az oktatás megújítási folyamatait, jól mozgósítod magad körül az embereket is. Ha az új kezdeményezések élére állsz, mások számára is teret nyitsz. Csak így tovább!",
                EvaluationLevel.Average => "Elég sok pontot gyűjtöttél, látszik, hogy nem zárkózol el olyan döntések meghozatalától, amelyek pozitív változásokat indítanak el az oktatásban. Kockázatot vállalni, persze nem könnyű. Segítséget jelenthet, ha biztonságos környezetet alakítasz ki magad körül, ahol annak az érzésnek is van helye, hogy nem minden kezdeményezésből lesz végül valami, sőt!",
                EvaluationLevel.Bad => "Kevés pontot sikerült gyűjtened. Talán kevéssé bízol abban, hogy ötleteid érdemi pozitív változásokat indítanak el az oktatásban, vagy hogy megérné a befektetett energia. Érdemes keresned olyan támogató kollégákat, közösséget, ahol és akikkel bátrabban tudsz új ötleteket felvetni, kezdeményezni.",
                _ => string.Empty
            },
            StatType.Creativity => level switch
            {
                EvaluationLevel.Good => "Nagyon sok pontot szereztél, látszik, hogy képes vagy több oldalról is megközelíteni az oktatást és új szempontokat, ötleteket felvetni. Elkötelezettséged a kreatív, új megoldások iránt nemcsak a felsőoktatás megújítását segítheti elő, hanem mások számára is inspiráló lehet.",
                EvaluationLevel.Average => "Elég sok pontot szereztél, látszódik, hogy nyitott vagy az innovációs folyamatban arra, hogy eltérj a megszokottól és alternatívákban is gondolkodj. Érdemes a jövőben akár gyakrabban is megosztani az ötleteidet olyan kollégákkal, akik más szakterületről és más háttérrel érkeztek, hiszen az új perspektíváik téged is új ötletekre, oktatási projektekre sarkallhat.",
                EvaluationLevel.Bad => "Kevés pontot sikerült gyűjtened, inkább az ismert megoldásokat keresed, és kevésbé az újdonságokat az oktatás területén. Nehéz az oktatói kreativitásban fejlődni, de a későbbiekben érdemes majd megfigyelni, hogy mások milyen megoldásokat alkalmaznak hasonló helyzetekre; esetleg megosztani az ötleteidet olyanokkal, akik máshogy gondolkodnak, akik új szempontokat vethetnek fel számodra.",
                _ => string.Empty
            },
            StatType.Cooperation => level switch
            {
                EvaluationLevel.Good => "Nagyon sok pontot szereztél, látszik, hogy tudatosan és hatékonyan működsz együtt másokkal. Figyelsz másokra, lehet rád számítani a problémák megoldása során. Jó példát mutatsz az együttműködésben, hiszen a csapatod számára te is biztonságos, inspiráló közeget teremtesz. Remek lehet veled csapatban dolgozni!",
                EvaluationLevel.Average => "Elég sok pontot szereztél, látszik, hogy képes vagy másokkal közösen dolgozni, és nyitott vagy az együttműködésre. Törekszel mások igényeinek figyelembe vételére. Érdemes a későbbiekben is tudatosan figyelni arra, hogy aktívabban vond be a csapattagokat, illetve nyitottan kezeld a visszajelzéseiket.",
                EvaluationLevel.Bad => "Kevés pontot sikerült gyűjtened, talán kevésbé érzed komfortosnak az együttműködési helyzeteket, esetleg nehezen találod meg a szereped a közös munkában. Érdemes a későbbiekben tudatosan figyelni arra, hogyan tudnád jobban kihasználni a csapatmunka adta előnyöket, és keresni azokat a helyzeteket, ahol biztonságos környezetben gyakorolhatod a közös döntéshozatalt és az empatikus figyelmet.",
                _ => string.Empty
            },
            _ => string.Empty
        };
    }

    private static string GetHalftimeText(StatType statType, EvaluationLevel level)
    {
        return statType switch
        {
            StatType.SelfReflection => level switch
            {
                EvaluationLevel.Good =>
                    "Már most látszik, hogy nyitott vagy az önreflexióra, az oktatás, innovatív gyakorlatod elemzésére, értékelésére, sokat fejlődtél e területen.",

                EvaluationLevel.Average =>
                    "Már most látszik, hogy az oktatásod és innovatív gyakorlatod elemzésében, értékelésében elindultál a fejlődés útján.",

                EvaluationLevel.Bad =>
                    "Érdemes jobban odafigyelned az oktatásod, innovatív gyakorlatod elemzésére, értékelésére, mert ennél többet is lehet fejlődni az önreflexióban.",

                _ => string.Empty
            },

            StatType.Competency => level switch
            {
                EvaluationLevel.Good =>
                    "Már most látszik, hogy fontos neked az oktatói szakmai felkészültség, sokat fejlődtél e területen.",

                EvaluationLevel.Average =>
                    "Már most látszik, hogy az oktatói szakmai felkészültség területén elindultál a fejlődés útján.",

                EvaluationLevel.Bad =>
                    "Érdemes jobban odafigyelned, az oktatói szakmai felkészültséged tudatos fejlesztésére, mert ennél többet is lehet fejlődni a felkészültségben.",

                _ => string.Empty
            },

            StatType.Initiative => level switch
            {
                EvaluationLevel.Good =>
                    "Már most látszik, hogy fontos neked a kezdeményezőkészség, a változtatásra alkalmas helyzetek kihasználása, sokat fejlődtél e területen.",

                EvaluationLevel.Average =>
                    "Már most látszik, hogy a kezdeményezőkészség, a változtatásra alkalmas helyzetek kihasználása terén elindultál a fejlődés útján.",

                EvaluationLevel.Bad =>
                    "Érdemes jobban odafigyelned a kezdeményezésre, a változtatásra alkalmas helyzetek megtalálására, mert ennél többet is lehet fejlődni a kezdeményezőkészség területén.",

                _ => string.Empty
            },

            StatType.Creativity => level switch
            {
                EvaluationLevel.Good =>
                    "Már most látszik, hogy nyitott vagy a kreativitásra, új nézőpontok és ötletek bevonására, sokat fejlődtél e területen.",

                EvaluationLevel.Average =>
                    "Már most látszik, hogy a kreativitásban, az új nézőpontok, ötletek keresésében elindultál a fejlődés útján.",

                EvaluationLevel.Bad =>
                    "Érdemes jobban odafigyelned, hogy új nézőpontokat, ötleteket vonj be az oktatási gyakorlatodba, mert ennél többet is lehet fejlődni a kreativitás területén.",

                _ => string.Empty
            },

            StatType.Cooperation => level switch
            {
                EvaluationLevel.Good =>
                    "Már most látszik, hogy nyitott vagy az együttműködésre, közös problémamegoldásra, sokat fejlődtél e területen.",

                EvaluationLevel.Average =>
                    "Már most látszik, hogy az együttműködés, a közös problémamegoldás területén elindultál a fejlődés útján.",

                EvaluationLevel.Bad =>
                    "Érdemes jobban odafigyelned, a másokkal való együttműködésre, közös problémamegoldásra, mert ennél többet is lehet fejlődni az együttműködésben.",

                _ => string.Empty
            },

            _ => string.Empty
        };
    }
}
