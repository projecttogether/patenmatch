import { useState } from "react";
import useSWR from "swr";

export function useTargetGroups(language) {
  const [selectedTargetGroup, setSelectedTargetGroup] = useState({});
  console.log("In useTargetGroups", process.env.NEXT_PUBLIC_API_URL);
  const { data } = useSWR(
    `${process.env.NEXT_PUBLIC_API_URL}/v1/target_group?language=${language}`,
    (...args) =>
      fetch(...args)
        .then((res) => res.json())
        .then((data) => {
          setSelectedTargetGroup(data[0]);
          return data;
        }),
    {
      revalidateOnFocus: false,
      fallbackData: [
        {
          id: 0,
          name: "Family",
          description:
            "You are looking for companionship and support in various matters for your, or a, family.",
        },
        {
          id: 1,
          name: "Child (up to 12 years)",
          description:
            "You are looking for a peer for a child, who will assist and support with schoolwork, reading, and social relationships.",
        },
        {
          id: 2,
          name: "Senior",
          description:
            "You are looking for a peer who take care of the arrival process of seniors in Germany.",
        },
        {
          id: 3,
          name: "Individual (Adult)",
          description:
            "As an adult, you are looking for a person who can help you with daily challenges within the arrival process in Germany but also to build new social contacts and friendships.",
        },
        {
          id: 4,
          name: "Adolescent",
          description:
            "As an adolescent, your peer will help you arrive and make friends in the best way possible.",
        },
        {
          id: 5,
          name: "Student",
          description:
            "As a student, you will be supported in your daily studies and in making friends, so that your time at the university will be more fun.",
        },
      ],
    },
    [language],
  );

  return { data, selectedTargetGroup, setSelectedTargetGroup };
}
