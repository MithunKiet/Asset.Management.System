export interface ScheduleJobRequest {
    minutes: string;
    hours: string;
    dayOfMonth?: string;
    month?: string;
    dayOfWeek: string;
}
