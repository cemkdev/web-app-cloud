
import { Inject, Injectable } from '@angular/core';
import {
  HubConnection,
  HubConnectionBuilder,
  HubConnectionState
} from '@microsoft/signalr';

interface HubSession {
  connection: HubConnection;
  startPromise?: Promise<void>;
  retryTimer?: ReturnType<typeof setTimeout>;
}

@Injectable({
  providedIn: 'root'
})
export class SignalRService {

  private readonly sessions = new Map<string, HubSession>();
  private readonly retryDelayMs = 2000;

  constructor(@Inject('baseSignalRUrl') private baseSignalRUrl: string) { }

  private getOrCreate(hubUrl: string): HubSession {
    const existing = this.sessions.get(hubUrl);

    if (existing) {
      return existing;
    }

    const connection = new HubConnectionBuilder()
      .withUrl(this.baseSignalRUrl + hubUrl)
      .withAutomaticReconnect()
      .build();

    const session: HubSession = { connection };

    connection.onreconnecting(error => {
      console.warn(`SignalR reconnecting: ${hubUrl}`, error);
    });

    connection.onreconnected(() => {
      console.log(`SignalR reconnected: ${hubUrl}`);
    });

    connection.onclose(error => {
      if (this.sessions.get(hubUrl) !== session) {
        return;
      }

      console.warn(`SignalR disconnected: ${hubUrl}`, error);
      this.scheduleRetry(hubUrl, session);
    });

    this.sessions.set(hubUrl, session);

    return session;
  }

  start(hubUrl: string): void {
    const session = this.getOrCreate(hubUrl);

    if (session.retryTimer) {
      clearTimeout(session.retryTimer);
      session.retryTimer = undefined;
    }

    if (
      session.startPromise ||
      session.connection.state !== HubConnectionState.Disconnected
    ) {
      return;
    }

    session.startPromise = session.connection.start()
      .then(() => {
        if (this.sessions.get(hubUrl) === session) {
          console.log(`SignalR connected: ${hubUrl}`);
        }
      })
      .catch(error => {
        if (this.sessions.get(hubUrl) === session) {
          console.warn(`SignalR connection failed: ${hubUrl}`, error);
          this.scheduleRetry(hubUrl, session);
        }
      })
      .finally(() => {
        session.startPromise = undefined;
      });
  }

  private scheduleRetry(hubUrl: string, session: HubSession): void {
    if (
      this.sessions.get(hubUrl) !== session ||
      session.retryTimer
    ) {
      return;
    }

    session.retryTimer = setTimeout(() => {
      session.retryTimer = undefined;

      if (this.sessions.get(hubUrl) === session) {
        this.start(hubUrl);
      }
    }, this.retryDelayMs);
  }

  on(
    hubUrl: string,
    procedureName: string,
    callback: (...args: any[]) => void
  ): void {
    const session = this.getOrCreate(hubUrl);

    session.connection.off(procedureName);
    session.connection.on(procedureName, callback);

    this.start(hubUrl);
  }

  invoke(
    hubUrl: string,
    procedureName: string,
    message: any,
    successCallback?: (value: any) => void,
    errorCallback?: (error: any) => void
  ): void {
    const session = this.getOrCreate(hubUrl);

    this.start(hubUrl);

    const startPromise = session.startPromise ?? Promise.resolve();

    void startPromise
      .then(() => session.connection.invoke(procedureName, message))
      .then(result => successCallback?.(result))
      .catch(error => {
        if (errorCallback) {
          errorCallback(error);
        } else {
          console.error(`SignalR invoke failed: ${hubUrl}`, error);
        }
      });
  }

  stopAll(): void {
    for (const [hubUrl, session] of this.sessions) {
      this.sessions.delete(hubUrl);

      if (session.retryTimer) {
        clearTimeout(session.retryTimer);
      }

      void session.connection.stop().catch(error => {
        console.warn(`SignalR stop failed: ${hubUrl}`, error);
      });
    }
  }
}
