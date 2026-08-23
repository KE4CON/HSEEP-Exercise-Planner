using ExercisePlanner.UI.Models;

namespace ExercisePlanner.UI.ViewModels;

/// <summary>
/// A plain-language glossary of the HSEEP terms the app uses — so a newcomer never hits a word they
/// have to go look up (the "teaches you as you go" goal).
/// </summary>
public sealed class HelpViewModel(ExerciseDraft draft) : StepViewModel(draft)
{
    public override string Title => "Help & glossary";

    public override string Description =>
        "New to HSEEP? Here's every term this app uses, in plain language. Nothing here to fill in — "
        + "just a reference you can come back to any time.";

    public IReadOnlyList<GlossaryEntry> Entries { get; } =
    [
        new("HSEEP", "Homeland Security Exercise and Evaluation Program — FEMA's standard way to plan, "
            + "run, and learn from emergency-preparedness exercises. This app follows it so your documents "
            + "come out doctrine-correct."),
        new("Exercise type", "How the exercise is run, simplest to most involved: Seminar, Workshop, "
            + "Tabletop, Game (all discussion-based), then Drill, Functional, Full-Scale (operations-based). "
            + "The type decides which documents you need."),
        new("Discussion-based vs operations-based", "Discussion-based exercises talk through a scenario "
            + "(led by a facilitator, built around a Situation Manual). Operations-based exercises actually "
            + "do things in real time (driven by a Master Scenario Events List)."),
        new("Objective", "One clear thing you want the exercise to achieve. Write it SMART: Specific, "
            + "Measurable, Achievable, Relevant, Time-bound — e.g. \"establish backup communications within "
            + "30 minutes.\""),
        new("Core capability", "One of the 32 national capabilities (like Operational Communications or "
            + "Public Information and Warning). Each objective is tied to the capability it exercises — the "
            + "app suggests the likely ones from your objective's wording."),
        new("Capability target & critical task", "Under a capability: the performance standard to hit "
            + "(target) and the specific actions an evaluator watches for (critical tasks)."),
        new("Mission areas", "The five phases of emergency management: Prevention, Protection, Mitigation, "
            + "Response, Recovery. An exercise usually focuses on one or two."),
        new("SitMan (Situation Manual)", "The participant handbook for a discussion-based exercise — "
            + "background, objectives, and the discussion questions for each module."),
        new("ExPlan (Exercise Plan)", "The \"how it runs\" document for an operations-based exercise, for "
            + "players and observers. It deliberately leaves out the detailed scenario."),
        new("C/E Handbook", "The Controller/Evaluator Handbook — the control and evaluation staff's guide, "
            + "including the full scenario and who is assigned where."),
        new("MSEL", "Master Scenario Events List — the timed \"injects\" (scripted events) that drive an "
            + "operations-based exercise, in scenario-time order."),
        new("Inject", "One scripted event delivered during play — e.g. \"the primary repeater goes off the "
            + "air\" — with who delivers it and what response you expect."),
        new("EEG", "Exercise Evaluation Guide — the evaluator's data-collection form for one capability, "
            + "listing its targets and critical tasks with space to rate performance."),
        new("AAR/IP", "After-Action Report / Improvement Plan — what happened, what worked, what to "
            + "improve, and the corrective actions to fix each gap."),
        new("Finding", "An observation from the exercise: a strength (something that went well) or an area "
            + "for improvement (a gap to fix)."),
        new("Corrective action", "A specific fix for an area for improvement, with an owner and a due "
            + "date. The app tracks these to closure — even across exercises."),
        new("Extent of Play Agreement", "A short agreement with a participating organization about how far "
            + "it will play in the exercise."),
        new("Functional group", "How the room is split for discussion (e.g. Radio Room, Public "
            + "Information). Each group can get its own discussion questions."),
        new("FOUO / CUI", "Handling markings for sensitive material: For Official Use Only / Controlled "
            + "Unclassified Information. Set it and the app stamps every document; it never publishes or "
            + "sends anything on its own."),
        new("Enter once, generate all", "The idea behind this app: you enter the exercise information one "
            + "time, and it fills every HSEEP document for you — change something once and regenerate.")
    ];
}
