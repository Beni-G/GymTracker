export interface RoutineItemResponse {
  id: number;
  routineId: number;
  exerciseId: number;
  exerciseName: string;
  order: number;
  targetSets: number;
  targetWeightKg?: number | null;
  targetReps?: number | null;
  targetDurationSeconds?: number | null;
}

export interface RoutineResponse {
  id: number;
  name: string;
  isArchived: boolean;
  items: RoutineItemResponse[];
}

export interface CreateRoutineRequest {
  name: string;
}

export interface RoutineItemInput {
  id?: number | null;
  exerciseId: number;
  order: number;
  targetSets: number;
  targetWeightKg?: number | null;
  targetReps?: number | null;
  targetDurationSeconds?: number | null;
}

export interface UpdateRoutineRequest {
  name: string;
  isArchived: boolean;
  items: RoutineItemInput[];
}