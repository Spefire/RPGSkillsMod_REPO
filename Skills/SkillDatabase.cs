using System.Collections.Generic;

public static class SkillDatabase
{
    private class ClassSkills
    {
        public readonly Skill Primary;
        public readonly Skill Secondary;

        public ClassSkills(Skill primary, Skill secondary)
        {
            Primary = primary;
            Secondary = secondary;
        }
    }

    private static readonly Dictionary<PlayerClass, ClassSkills> Skills = new Dictionary<PlayerClass, ClassSkills>()
    {
        {
            PlayerClass.None,
            new ClassSkills(new Skill(), new Skill())
        },
        {
            PlayerClass.Druid,
            new ClassSkills(new NaturesBlessingSkill(), new RaiseDeadSkill())
        },
        {
            PlayerClass.Warrior,
            new ClassSkills(new BerserkSkill(), new PredatorSenseSkill())
        },
        {
            PlayerClass.Scout,
            new ClassSkills(new MiniRunnerSkill(), new TreasureSenseSkill())
        },
        {
            PlayerClass.Paladin,
            new ClassSkills(new DivineTauntSkill(), new ShockwaveSkill())
        },
        {
            PlayerClass.Mage,
            new ClassSkills(new PhantomSkill(), new ReinforceSkill())
        },
        {
            PlayerClass.Enchanter,
            new ClassSkills(new TransmutationSkill(), new TeleportationSkill())
        },
        {
            PlayerClass.Soldier,
            new ClassSkills(new KaboumSkill(), new UnlimitedChargesSkill())
        },
        {
            PlayerClass.Witch,
            new ClassSkills(new RikikiSkill(), new DoomSkill())
        }
    };

    public static IEnumerable<Skill> All()
    {
        foreach (ClassSkills classSkills in Skills.Values)
        {
            yield return classSkills.Primary;
            yield return classSkills.Secondary;
        }
    }

    public static Skill Get(PlayerClass playerClass, SkillSlot slot)
    {
        ClassSkills classSkills = Skills[playerClass];

        return slot == SkillSlot.Primary ? classSkills.Primary : classSkills.Secondary;
    }
}