import { TrackingType } from "../../../core/models/tracking-type.models";

export { TrackingType };

export interface ExerciseResponse {
  id: number;
  name: string;
  categoryId: number;
  trackingType: TrackingType;
  defaultNotes?: string | null;
}

export interface CreateExerciseRequest {
  name: string;
  categoryId: number;
  trackingType: TrackingType;
  defaultNotes?: string | null;
}

export interface UpdateExerciseRequest {
  name: string;
  categoryId: number;
  trackingType: TrackingType;
  defaultNotes?: string | null;
}