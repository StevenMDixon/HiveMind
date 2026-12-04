import {Stack, Box } from "@mui/material";

import CustomForm from "@/components/CustomForm";
import { type CustomFormField } from '@/components/FormFields';
import { type ProgramStrategy, type ProgramStrategyLineup, type ProgramStrategyEvent, type ProgramStrategyRotation } from '../types';

import { useProgramStrategyUpdateHook } from '../hooks/programStrategyHooks';

import { useState } from 'react'


import { useNavigate } from "react-router-dom";

import CustomTabGroup from '@/components/TabGroup';
import ProgramRotationGrid from "./ProgramRotationGrid";
import ProgramEventGrid from "./ProgramEventGrid";
import ProgramPlayoutsGrid from "./ProgramPlayoutsGrid";


interface ProgramStrategyLayoutProps {
    strategy: ProgramStrategy;
}

const ProgramStrategyLayout = ({ strategy }: ProgramStrategyLayoutProps) => {

    const { mutateAsync: saveStrategy } = useProgramStrategyUpdateHook();
    const navigate = useNavigate();

    const [lineups, setLineupsData] = useState<ProgramStrategyLineup[]>(strategy.programStrategyItems ?? []);
    const [events, setEventsData] = useState<ProgramStrategyEvent[]>(strategy.programStrategyEvents ?? []);
    const [rotations, setRotationData] = useState<ProgramStrategyRotation[]>(strategy.programStrategyRotations ?? []);

    const strategyFields = [
        { name: 'active', display: "Active", type: "Switch", initialValue: strategy.active },
        { name: 'name', display: "Name", type: "Text", initialValue: strategy.name },
        { name: 'advancedDays', display: "Days to Schedule", type: "Number", initialValue: strategy.advancedDays },
        { name: 'lastScheduleDate', display: "Last Scheduled Date", type: "Date", initialValue: strategy.lastScheduleDate }
    ] as CustomFormField[];

    const saveProgramStrategy = async (e: ProgramStrategy) => {
        const newData = {
            id: e.id,
            name: e.name,
            lastScheduleDate: e.lastScheduleDate,
            active: e.active,
            advancedDays: e.advancedDays,
            programStrategyItems: lineups,
            programStrategyEvents: events.map(x => ({ ...x, eventDate: new Date(x.eventDate).toISOString().split("T")[0] })),
            programStrategyRotations: rotations.map(x => ({ ...x, startDate: new Date(x.startDate).toISOString().split("T")[0] }))
        } as ProgramStrategy

        try {
            await saveStrategy(newData);
            navigate(-1);
        }
        catch (error) {
            console.error(error);
        }
    }

    return (
        <Box sx={{ mt: 5 }}>
                <Stack sx={{ width: '100%' }}>
                    <Box sx={{ width: '100%' }}>
                    <CustomForm title="Editing Program Strategy" save={saveProgramStrategy} initialValue={strategy} fields={strategyFields}/>
                    </Box>
                    <CustomTabGroup>
                        <ProgramPlayoutsGrid data-label="Playout" lineups={lineups} update={setLineupsData} strategy={strategy}/>
                        <ProgramEventGrid data-label="Events" events={events} update={setEventsData} strategy={strategy}/>
                        <ProgramRotationGrid data-label="Show Rotations" rotations={rotations} update={setRotationData} strategy={strategy}/>
                    </CustomTabGroup>
                </Stack>            
        </Box>
    )
}

export default ProgramStrategyLayout;