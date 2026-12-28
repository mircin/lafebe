namespace Lafebe.Tests;

public class SecretTests
{
    private const string Secret = "secret";
    private const string Sentence = "The inn is for sale.";
    private const string Avoids = "If this comes up, you avoid the subject.";

    /// <summary>
    /// Asiye owns the secret and talks to Hatice, who talks to Veli. Nobody has heard anything yet.
    /// </summary>
    private static KnowledgeWorld Village(int hatice, int asiye = 100, bool isSecret = true, EngineSettings? settings = null)
    {
        settings ??= new EngineSettings();
        settings.TalkChance = 100;
        settings.EagernessDays = 0; // Whether somebody talks at all is easier to see when they never tire of it.
        var world = new KnowledgeWorld(settings);
        world.AddPerson("asiye", new Traits { Talkativeness = asiye });
        world.AddPerson("hatice", new Traits { Talkativeness = hatice });
        world.AddPerson("veli", new Traits { Talkativeness = 0 });
        foreach (string name in new[] { "Asiye", "Hatice", "Veli" })
            world.SetPersonText(name.ToLowerInvariant(), name);
        world.AddRelationship("asiye", "hatice");
        world.AddRelationship("hatice", "veli");
        world.AddClaim(Secret, "inn");
        world.SetClaimText(Secret, Sentence);
        if (isSecret)
            world.SetSecret(Secret, "asiye");
        return world;
    }

    /// <summary>Long enough for anyone who is willing to tell to have done so.</summary>
    private static List<Telling> LiveAMonth(KnowledgeWorld world)
    {
        var tellings = new List<Telling>();
        for (int day = 1; day <= 30; day++)
            tellings.AddRange(world.AdvanceDay(day));
        return tellings;
    }

    [Fact]
    public void The_owner_never_tells_it_even_if_it_comes_back_to_them()
    {
        var world = Village(hatice: 0, asiye: 100);
        world.ShowProof("asiye", Secret);
        world.Tell("veli", "asiye", Secret, day: 0);

        Assert.Empty(LiveAMonth(world));
        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("asiye", Secret).Kind);
    }

    [Theory]
    [InlineData(59, true, false)]
    [InlineData(60, true, true)]
    [InlineData(59, false, true)]
    public void Only_talkative_people_pass_on_a_secret(int talkativeness, bool isSecret, bool tells)
    {
        var world = Village(talkativeness, isSecret: isSecret);
        world.Tell("asiye", "hatice", Secret, day: 0);

        Assert.Equal(tells ? SpeechKind.Claim : SpeechKind.Silence, world.WhatWouldSay("hatice", Secret).Kind);
        Assert.Equal(tells, LiveAMonth(world).Exists(telling => telling.SpeakerId == "hatice" && telling.ListenerId == "veli"));
    }

    // For those who heard it from somebody else it is gossip, however quiet they are.
    [Fact]
    public void Someone_who_did_not_hear_it_from_the_owner_passes_it_on_like_anything_else()
    {
        var world = Village(hatice: 1);
        world.Tell("veli", "hatice", Secret, day: 0);

        Assert.Equal(SpeechKind.Claim, world.WhatWouldSay("hatice", Secret).Kind);
        world.AddRelationship("hatice", "asiye");
        Assert.Contains(Enumerable.Range(1, 2000).SelectMany(day => world.AdvanceDay(day)),
            telling => telling.SpeakerId == "hatice" && telling.ListenerId == "asiye");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Someone_who_heard_it_from_the_owner_keeps_it_even_if_others_told_them_too(bool ownerFirst)
    {
        var world = Village(hatice: 59);
        foreach (string teller in ownerFirst ? new[] { "asiye", "veli" } : new[] { "veli", "asiye" })
            world.Tell(teller, "hatice", Secret, day: 0);

        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("hatice", Secret).Kind);
        Assert.Empty(LiveAMonth(world));
    }

    [Fact]
    public void The_settings_decide_who_is_too_talkative()
    {
        var world = Village(hatice: 60, settings: new EngineSettings { TellSecretsAtTalkativeness = 61 });
        world.Tell("asiye", "hatice", Secret, day: 0);

        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("hatice", Secret).Kind);
    }

    [Fact]
    public void Those_who_keep_a_secret_still_talk_about_other_things()
    {
        var world = Village(hatice: 59);
        world.AddClaim("weather", "weather");
        world.Tell("asiye", "hatice", Secret, day: 0);
        world.Tell("asiye", "hatice", "weather", day: 0);

        Telling telling = Assert.Single(LiveAMonth(world), telling => telling.SpeakerId == "hatice");
        Assert.Equal("weather", telling.ClaimId);
    }

    [Fact]
    public void The_game_can_make_anyone_tell_a_secret()
    {
        var world = Village(hatice: 0);

        Assert.True(world.Tell("asiye", "hatice", Secret, day: 0).IsNew);
        Assert.True(world.Tell("hatice", "veli", Secret, day: 0).IsNew);
        Assert.Equal("hatice", Assert.Single(world.GetBelief("veli", Secret).Hearings).FromId);
    }

    [Fact]
    public void A_secret_has_one_owner()
    {
        var world = Village(hatice: 100);
        world.Tell("asiye", "hatice", Secret, day: 0);
        world.SetSecret(Secret, "hatice");

        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("hatice", Secret).Kind);
        Assert.Throws<ArgumentException>(() => world.SetSecret(Secret, "nobody"));
        Assert.Throws<ArgumentException>(() => world.SetSecret("nothing", "asiye"));
    }

    // The character text
    [Fact]
    public void The_text_tells_only_those_who_heard_it_from_the_owner_that_it_is_a_secret()
    {
        var world = Village(hatice: 50);
        world.ShowProof("asiye", Secret);
        world.Tell("asiye", "hatice", Secret, day: 0);
        world.Tell("hatice", "veli", Secret, day: 0);

        Assert.Contains($"\"{Sentence}\"\n  Nobody has talked to you about this. You saw proof of this with your own eyes. "
            + $"You believe it. This is your own secret. {Avoids}", world.DescribeCharacter("asiye"));
        Assert.Contains($"Asiye told you this as a secret. {Avoids}", world.DescribeCharacter("hatice"));
        // Veli heard it from Hatice, and nothing tells them that it is a secret or whose.
        Assert.Contains($"\"{Sentence}\"\n  You heard this from Hatice.", world.DescribeCharacter("veli"));
        Assert.DoesNotContain("secret", world.DescribeCharacter("veli"));
        Assert.DoesNotContain("Asiye", world.DescribeCharacter("veli"));
    }

    [Fact]
    public void The_text_of_a_talkative_person_says_that_it_is_a_secret_and_that_they_tell_it()
    {
        var world = Village(hatice: 60);
        world.Tell("asiye", "hatice", Secret, day: 0);

        Assert.Contains("Asiye told you this as a secret. If this comes up, you say", world.DescribeCharacter("hatice"));
    }

    [Fact]
    public void The_text_of_those_who_do_not_know_the_secret_has_no_trace_of_it()
    {
        var world = Village(hatice: 50);
        world.ShowProof("asiye", Secret);

        Assert.Equal(Village(hatice: 50, isSecret: false).DescribeCharacter("hatice"), world.DescribeCharacter("hatice"));
        Assert.DoesNotContain("Asiye", world.DescribeCharacter("veli"));
        Assert.DoesNotContain("secret", world.DescribeCharacter("veli"));
    }

    [Fact]
    public void The_text_does_not_mention_secrets_when_the_claim_is_none()
    {
        var world = Village(hatice: 50, isSecret: false);
        world.Tell("asiye", "hatice", Secret, day: 0);

        Assert.DoesNotContain("secret", world.DescribeCharacter("hatice"));
    }

    // Together with defending and lying
    /// <summary>
    /// Duran steals and Halil is blamed. Idris saw that Duran did it and also thinks that Halil is honest.
    /// Everybody has heard that Halil steals.
    /// </summary>
    private static KnowledgeWorld Theft(int idris = 50)
    {
        var world = new KnowledgeWorld();
        world.AddPerson("halil");
        world.AddPerson("duran", new Traits { Honesty = 0, Talkativeness = 100 });
        world.AddPerson("idris", new Traits { Honesty = 100, Talkativeness = idris });
        world.AddPerson("nazli");
        world.AddClaim("halil_steals", "bread", "halil", Tone.Bad);
        world.AddClaim("halil_honest", "bread", "halil", Tone.Good);
        world.AddClaim("duran_steals", "bread", "duran", Tone.Bad);
        world.AddContradiction("halil_steals", "halil_honest");
        world.AddContradiction("halil_steals", "duran_steals");
        world.SetBelief("idris", "halil_honest", 90);
        world.ShowProof("idris", "duran_steals");
        world.ShowProof("duran", "duran_steals");
        world.Tell("nazli", "idris", "halil_steals", day: 0);
        world.Tell("nazli", "duran", "halil_steals", day: 0);
        return world;
    }

    [Fact]
    public void A_keeper_defends_without_giving_the_secret_away()
    {
        var world = Theft();
        Assert.Equal("duran_steals", world.WhatWouldSay("idris", "halil_steals").ClaimId);

        // Nobody asked Idris to keep it, as long as Duran did not tell them.
        world.SetSecret("duran_steals", "duran");
        Assert.Equal("duran_steals", world.WhatWouldSay("idris", "halil_steals").ClaimId);
        world.Tell("duran", "idris", "duran_steals", day: 0);

        Assert.True(world.WouldDefend("idris", "halil_steals"));
        Assert.Equal("halil_honest", world.WhatWouldSay("idris", "halil_steals").ClaimId);
    }

    [Fact]
    public void A_talkative_person_defends_with_the_secret()
    {
        var world = Theft(idris: 60);
        world.SetSecret("duran_steals", "duran");
        world.Tell("duran", "idris", "duran_steals", day: 0);

        Assert.Equal("duran_steals", world.WhatWouldSay("idris", "halil_steals").ClaimId);
    }

    [Fact]
    public void A_keeper_does_not_even_deny_a_secret()
    {
        var world = Theft();
        world.SetSecret("halil_steals", "nazli");

        Assert.False(world.WouldDefend("idris", "halil_steals"));
        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("idris", "halil_steals").Kind);
    }

    [Fact]
    public void The_owner_lies_to_protect_the_secret_but_is_silent_about_the_secret_itself()
    {
        var world = Theft();
        world.Tell("nazli", "duran", "duran_steals", day: 0);
        Assert.Equal(SpeechKind.Lie, world.WhatWouldSay("duran", "duran_steals").Kind);

        world.SetSecret("duran_steals", "duran");

        Assert.Equal(LieMotive.HideGuilt, world.WhatWouldSay("duran", "halil_steals").Motive);
        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("duran", "duran_steals").Kind);
    }

    [Fact]
    public void A_lie_that_is_a_secret_to_keep_is_not_told_about_anything_else_either()
    {
        var world = Theft();
        world.SetBelief("duran", "halil_honest", 90);
        world.ShowProof("duran", "duran_steals");
        world.Tell("nazli", "duran", "halil_honest", day: 0);
        Assert.Equal("halil_steals", world.WhatWouldSay("duran", "halil_honest").ClaimId);

        world.SetSecret("halil_steals", "duran");

        Assert.Equal(SpeechKind.Silence, world.WhatWouldSay("duran", "halil_honest").Kind);
    }
}
