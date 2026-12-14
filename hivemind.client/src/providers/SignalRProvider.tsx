import {
    createContext,
    useContext,
    useEffect,
    useState,
    type ReactNode,
} from "react";

import {
    HubConnectionBuilder,
    HubConnectionState,
    LogLevel,
} from "@microsoft/signalr";

import { useQueryClient } from "@tanstack/react-query";

import { importKeys } from "./importKeys.ts";
import { schedulerKeys } from "./schedulerKeys.ts";
import type { BackgroundServiceStatus } from "./types.ts";
import { libraryKeys } from "@/features/libraries/api/queryKeys.ts";
import { batchKeys } from "@/features/batches/api/queryKeys.ts";

interface HubContextValue {
    connected: boolean;
}

const HubContext = createContext<HubContextValue | null>(null);

interface Props {
    children: ReactNode;
}

export function HubProvider({ children }: Props) {
    const queryClient = useQueryClient();
    const [connected, setConnected] = useState(false);

    useEffect(() => {
        const connection = new HubConnectionBuilder()
            .withUrl("/hubs/services")
            .withAutomaticReconnect()
            .configureLogging(LogLevel.Debug)
            .build();

        // Register event handlers before starting the connection.
        connection.on("ImportUpdated", (status: BackgroundServiceStatus) => {
            console.log(status)
            
            queryClient.setQueryData(
                importKeys.status,
                status
            );

            console.log(status.state)
            if (status.state.toString() === "Completed") {
              queryClient.invalidateQueries({
                  queryKey: [...libraryKeys.lists()],
              });
            }
        });

        // Register event handlers before starting the connection.
        connection.on("SchedulerUpdated", (status: BackgroundServiceStatus) => {
            console.log(status)
            
            queryClient.setQueryData(
                schedulerKeys.status,
                status
            );


            if (status.state.toString() === "Completed") {
              queryClient.invalidateQueries({
                  queryKey: [...batchKeys.lists()],
              });
            }
        });

        connection.onreconnecting(() => {
            setConnected(false);
        });

        connection.onreconnected(() => {
            setConnected(true);
        });

        connection.onclose(() => {
            setConnected(false);
        });

        let disposed = false;

        async function startConnection() {
            while (!disposed) {
                try {
                    if (
                        connection.state === HubConnectionState.Disconnected
                    ) {
                        await connection.start();
                    }

                    if (!disposed) {
                        setConnected(true);
                    }

                    break;
                } catch (error) {
                    console.error("SignalR connection failed:", error);

                    if (!disposed) {
                        await new Promise(resolve =>
                            setTimeout(resolve, 5000)
                        );
                    }
                }
            }
        }

        void startConnection();

        return () => {
            disposed = true;
            connection.off("ImportUpdated");
            connection.off("SchedulerUpdated");

            void connection.stop();
        };
    }, [queryClient]);

    return (
        <HubContext.Provider value={{ connected }}>
            {children}
        </HubContext.Provider>
    );
}

export function useHub() {
    const context = useContext(HubContext);

    if (!context) {
        throw new Error(
            "useHub must be used within HubProvider"
        );
    }

    return context;
}