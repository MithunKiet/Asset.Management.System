import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { BehaviorSubject, Subscription, fromEvent, merge } from 'rxjs';
import { throttleTime, filter } from 'rxjs/operators';
import { environment } from 'src/environments/environment';

@Injectable({ providedIn: 'root' })
export class UserTrackingService {
    private hubConnection!: signalR.HubConnection;
    private activitySubscription?: Subscription;

    private userListSource = new BehaviorSubject<any[]>([]);
    userList$ = this.userListSource.asObservable();

    startConnection(token: string) {

        // ⭐ IMPORTANT: already connected? do nothing
        if (this.hubConnection && this.hubConnection.state === signalR.HubConnectionState.Connected) {
            return;
        }

        this.hubConnection = new signalR.HubConnectionBuilder()
            .withUrl(environment.signalR.hubUrl, {
                accessTokenFactory: () => token,
                withCredentials: true
            })
            .withAutomaticReconnect([0, 2000, 5000, 10000])
            .configureLogging(signalR.LogLevel.Information)
            .build();

        this.hubConnection.on("UpdateUserList", (users: any[]) => {
           
            this.userListSource.next(users);
        });

        this.hubConnection.start()
            .then(() => {
                console.log("SignalR Connected");
                this.initActivityTracking();
            })
            .catch(err => console.error("SignalR Error:", err));
    }

    private initActivityTracking() {
        if (this.activitySubscription) {
            this.activitySubscription.unsubscribe();
        }

        const mouseMove$ = fromEvent(document, 'mousemove');
        const keyDown$ = fromEvent(document, 'keydown');
        const click$ = fromEvent(document, 'click');
        const visibility$ = fromEvent(document, 'visibilitychange').pipe(
           filter(() => document.visibilityState === 'visible')
        );

        this.activitySubscription = merge(mouseMove$, keyDown$, click$, visibility$)
            .pipe(
                // Throttle for 10 seconds to limit network calls
                throttleTime(10000, undefined, { leading: true, trailing: false })
            )
            .subscribe(() => {
                if (this.hubConnection && this.hubConnection.state === signalR.HubConnectionState.Connected) {
                    this.hubConnection.invoke("UpdateActivity")
                        .catch(err => console.error("UpdateActivity failed", err));
                }
            });
    }


    // disconnectUser(userId: number) {
    //     if (!this.hubConnection) return Promise.resolve();

    //     return this.hubConnection
    //         .invoke("UserLoggedOut", userId)
    //         .catch(err => console.log("Invoke failed", err))
    //         .finally(() => this.hubConnection.stop());
    // }
    disconnectUser(userId: number) {
        if (!this.hubConnection) return Promise.resolve();

        return this.hubConnection
            .invoke("UserLoggedOut", userId)
            .catch(err => console.log("Invoke failed", err))
            .finally(() => this.stopConnection());
    }


    stopConnection() {
        if (this.activitySubscription) {
            this.activitySubscription.unsubscribe();
            this.activitySubscription = undefined;
        }

        if (this.hubConnection) {
            console.log('Stopping SignalR connection');
            this.hubConnection.stop();
            this.hubConnection = undefined!;
        }
    }



}

