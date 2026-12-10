namespace FitCheckApp.Core;

/// <summary>What kind of system an application is. YMS: yard management (dock doors, trailers, yard moves).</summary>
public enum AppCategory { WMS, TMS, YMS, ERP, EDI, CustomerPortal, Reporting, IntegrationPlatform, Finance, Other }

/// <summary>Where an application is in its life. Evaluating: a candidate being compared, not yet chosen.</summary>
public enum LifecycleStatus { Planned, Active, Retiring, Retired, Evaluating }

/// <summary>Whether an application has a feature, for the comparison matrix.</summary>
public enum FeatureAvailability { Yes, Partial, No }

/// <summary>How strong an application is at a feature, for the heat map. No ⇒ None.</summary>
public enum FeatureStrength { None, Low, Medium, High }

/// <summary>
/// What a price is charged per. Flat and Site cost once per site; the others take the site profile's size. Lane: every
/// lane of every gate (gates × lanes per gate).
/// </summary>
public enum PricingBasis { Flat, Site, User, License, DockDoor, Asset, Gate, Lane, JockeyUnit, Building, Transaction, Other }

/// <summary>How often a price is charged. Annual prices count as a twelfth each month.</summary>
public enum PriceFrequency { Monthly, Annual, OneTime }

/// <summary>Where a price came from.</summary>
public enum PriceSource { Quote, ListPrice, Estimate }

/// <summary>How much a site needs a feature, in a fit check. Must have is also a gate: an application without it is out.</summary>
public enum FeatureImportance { NotNeeded, NiceToHave, Important, MustHave }

/// <summary>
/// A fit check's answer: stay on the standard, switch to another application, the best fit (no standard is set), no
/// application meets every must-have, nothing is marked as needed yet, or several applications together.
/// </summary>
public enum FitVerdict { UseStandard, Switch, BestFit, NoneQualify, NothingSelected, Combination }
