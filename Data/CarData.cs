namespace PorscheSite.Data
{
    public record CarInfo(string Name, string Image, string FeaturesEn, string BenefitsEn, string FeaturesBg, string BenefitsBg);

    public static class CarData
    {
        public static readonly Dictionary<int, CarInfo> Cars = new()
        {
            { 1, new CarInfo(
                "Porsche 911 Turbo S", "cc1.png",
                "AWD, 640 hp, luxury interior.",
                "The ultimate daily supercar; it offers blistering acceleration combined with comfort and all-weather usability.",
                "AWD, 640 к.с., луксозен интериор.",
                "Перфектната суперкола за всеки ден; предлага зашеметяващо ускорение, комбинирано с комфорт и функционалност при всякакви метеорологични условия.") },
            { 2, new CarInfo(
                "Porsche Cayman GT4 RS", "cc2.png",
                "Mid-engine, 4.0L flat-six, aggressive aero.",
                "Delivers a raw, visceral racing experience with razor-sharp handling and an intoxicating engine note right behind your ears.",
                "Средно разположен 4.0L двигател, агресивна аеродинамика.",
                "Осигурява сурово състезателно изживяване с изключително прецизно управление и опияняващ звук на двигателя точно зад ушите ви.") },
            { 3, new CarInfo(
                "Porsche 918 Spyder", "cc3.png",
                "Hybrid V8 powertrain, 887 hp, carbon monocoque.",
                "A hypercar masterpiece providing futuristic performance and efficiency while maintaining legendary Porsche reliability and style.",
                "Хибриден V8 двигател, 887 к.с., карбоново шаси.",
                "Шедьовър сред хиперколите, предоставящ футуристична производителност и ефективност, запазвайки легендарната надеждност и стил на Porsche.") },
            { 4, new CarInfo(
                "Porsche 911 GT3 RS", "cc4.png",
                "High-revving naturally aspirated engine, extreme downforce.",
                @"Built for the track; it provides unmatched precision and ""telepathic"" steering for the purest driving enthusiasts.",
                "Високооборотен атмосферен двигател, екстремна притискаща сила.",
                @"Създаден за пистата; осигурява ненадмината точност и ""телепатично"" управление за най-запалените ентусиасти.") },
            { 5, new CarInfo(
                "Porsche 911 GT2 RS", "cc5.png",
                "700 hp twin-turbo, RWD, lightweight construction.",
                @"Known as the ""Widowmaker,"" it offers terrifyingly fast lap times and pure, uncompromising power for experienced drivers.",
                "700 к.с. туин-турбо, задно задвижване, олекотена конструкция.",
                @"Известен като ""Widowmaker"", той предлага ужасяващо бързи обиколки и чиста, безкомпромисна мощ за опитни шофьори.") },
        };
    }
}
