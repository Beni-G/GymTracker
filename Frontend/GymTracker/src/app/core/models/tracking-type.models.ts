export const TrackingType = {
  WeightAndReps: 1,
  RepsOnly: 2,
  Duration: 3,
} as const;

export type TrackingType = (typeof TrackingType)[keyof typeof TrackingType];

export interface TrackingTypeOption {
  label: string;
  value: TrackingType;
}

export const TRACKING_TYPE_OPTIONS: TrackingTypeOption[] = [
  { label: 'Weight & Reps', value: TrackingType.WeightAndReps },
  { label: 'Reps Only', value: TrackingType.RepsOnly },
  { label: 'Duration', value: TrackingType.Duration },
];

export const TRACKING_TYPE_LABELS: Record<TrackingType, string> = {
  [TrackingType.WeightAndReps]: 'Weight & Reps',
  [TrackingType.RepsOnly]: 'Reps Only',
  [TrackingType.Duration]: 'Duration',
};