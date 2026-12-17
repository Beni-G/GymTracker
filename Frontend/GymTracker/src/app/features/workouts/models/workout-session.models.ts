export interface WorkoutSetResponse {
  id: number;
  workoutSessionId: number;
  exerciseId: number;
  exerciseName: string;
  setNumber: number;
  weightKg: number | null;
  reps: number | null;
  durationSeconds: number | null;
  notes: string | null;
}

export interface WorkoutSessionResponse {
  id: number;
  workoutDate: string; // YYYY-MM-DD
  routineId: number | null;
  notes: string | null;
  sets: WorkoutSetResponse[];
}

export interface CreateWorkoutSessionRequest {
  workoutDate: string; // YYYY-MM-DD
  routineId?: number | null;
  notes?: string | null;
}

export interface WorkoutSetInput {
  id: number | null;
  exerciseId: number;
  setNumber: number;
  weightKg?: number | null;
  reps?: number | null;
  durationSeconds?: number | null;
  notes?: string | null;
}

export interface UpdateWorkoutSessionRequest {
  workoutDate: string; // YYYY-MM-DD
  routineId: number | null;
  notes: string | null;
  sets: WorkoutSetInput[];
}

export interface LastExercisePerformance {
  workoutDate: string;
  sessionNotes: string | null;
  sets: WorkoutSetResponse[];
}